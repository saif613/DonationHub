using DonationHub.Application.Events;
using DonationHub.Application.Exceptions;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Domain.Common;
using DonationHub.Domain.Common.Events;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Infrastructure.Implementaion.Repositories;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.UnitOfWorK
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AppDbContext _context;
        private readonly IDomainEventDispatcher _domainEventDispatcher;

        private readonly HashSet<IDomainEvent> _pendingDomainEvents = new(ReferenceEqualityComparer.Instance);
        private readonly HashSet<BaseEntity> _entitiesWithPendingEvents = new(ReferenceEqualityComparer.Instance);

        public UnitOfWork(AppDbContext context, IDomainEventDispatcher domainEventDispatcher)
        {
            _context = context;  
            _domainEventDispatcher = domainEventDispatcher;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                var domainEvents = CollectDomainEvents();

                var result = await _context.SaveChangesAsync(ct);

                // If an external transaction exists, defer dispatch.
                if (_context.Database.CurrentTransaction is not null)
                {
                    AddPendingDomainEvents(domainEvents);
                    return result;
                }

                // No external transaction: dispatch after saving.
                await _domainEventDispatcher.DispatchAsync(domainEvents, ct);

                ClearDomainEvents();

                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ConcurrencyException(ex);
            }
        }


        public async Task<T> ExcuteInTRansactionAsync<T>(Func<Task<T>> action, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            var result = await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    var actionResult = await action();

                    if (actionResult is Result { IsFailure: true })
                    {
                        await transaction.RollbackAsync(CancellationToken.None);

                        DiscardPendingDomainEvents();
                        ClearChangeTracker();

                        return actionResult;
                    }

                    await transaction.CommitAsync(ct);

                    return actionResult;
                }
                catch
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    DiscardPendingDomainEvents();
                    ClearChangeTracker();

                    throw;
                }
            });

            if (result is not Result { IsFailure: true })
            {
                await DispatchPendingDomainEventsAsync(ct);
            }

            return result;
        }

        public async Task ExcuteInTRansactionAsync(Func<Task> action, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    await action();

                    await transaction.CommitAsync(ct);
                }
                catch
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    DiscardPendingDomainEvents();
                    ClearChangeTracker();

                    throw;
                }
            });

            await DispatchPendingDomainEventsAsync(ct);
        }

        private List<IDomainEvent> CollectDomainEvents()
        {
            return _context.ChangeTracker
                .Entries<BaseEntity>()
                .Where(entry => entry.Entity.DomainEvents.Any())
                .SelectMany(entry => entry.Entity.DomainEvents)
                .ToList();
        }

        private void AddPendingDomainEvents(IEnumerable<IDomainEvent> domainEvents)
        {
            foreach (var domainEvent in domainEvents)
            {
                _pendingDomainEvents.Add(domainEvent);
            }

            var entities = _context.ChangeTracker
                .Entries<BaseEntity>()
                .Where(entry => entry.Entity.DomainEvents.Any())
                .Select(entry => entry.Entity);

            foreach (var entity in entities)
            {
                _entitiesWithPendingEvents.Add(entity);
            }
        }

        private async Task DispatchPendingDomainEventsAsync(CancellationToken ct)
        {
            if (_pendingDomainEvents.Count == 0)
                return;

            await _domainEventDispatcher.DispatchAsync(_pendingDomainEvents.ToList(), ct);

            foreach (var entity in _entitiesWithPendingEvents)
            {
                entity.ClearDomainEvents();
            }

            _pendingDomainEvents.Clear();
            _entitiesWithPendingEvents.Clear();
        }

        private void ClearDomainEvents()
        {
            var entities = _context.ChangeTracker
                .Entries<BaseEntity>()
                .Where(entry => entry.Entity.DomainEvents.Any())
                .Select(entry => entry.Entity)
                .ToList();

            foreach (var entity in entities)
            {
                entity.ClearDomainEvents();
            }
        }

        private void DiscardPendingDomainEvents()
        {
            _pendingDomainEvents.Clear();
            _entitiesWithPendingEvents.Clear();
        }

        public void ClearChangeTracker()
        {
            _context.ChangeTracker.Clear();
        }
    }
}

