using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using TestSupport.Builders;

namespace Infrastructure.Tests.Persistence;

[Collection(PostgresCollection.Name)]
public class PhoneNumberRepositoryTests
{
    private readonly PostgresFixture _fixture;

    public PhoneNumberRepositoryTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Add_and_read_round_trip()
    {
        Guid userId;
        Guid phoneNumberId;

        await using (var seed = _fixture.CreateContext())
        {
            var user = await PostgresTestData.SeedUserAsync(seed);
            var phoneNumber = new PhoneNumberBuilder()
                .WithOwner(user.Id)
                .WithNumber($"77{Guid.NewGuid():N}"[..9])
                .Build();

            var added = await new PhoneNumberRepository(seed).AddAsync(phoneNumber, TestContext.Current.CancellationToken);
            added.Should().NotBeNull();

            userId = user.Id;
            phoneNumberId = added!.Id;
        }

        await using var db = _fixture.CreateContext();
        var repository = new PhoneNumberRepository(db);

        var loaded = await repository.GetByIdAsync(phoneNumberId, TestContext.Current.CancellationToken);
        loaded.Should().NotBeNull();

        var all = await repository.GetAllAsync(userId, TestContext.Current.CancellationToken);
        all.Should().ContainSingle(p => p.Id == phoneNumberId);

        (await repository.GetCountAsync(userId, TestContext.Current.CancellationToken)).Should().Be(1);
    }

    [Fact]
    public async Task Changing_default_switches_the_previous_default_for_that_user_only()
    {
        Guid userAId;
        Guid userBId;
        Guid firstPhoneNumberId;
        Guid secondPhoneNumberId;
        Guid otherUsersPhoneNumberId;

        await using (var seed = _fixture.CreateContext())
        {
            var userA = await PostgresTestData.SeedUserAsync(seed);
            var userB = await PostgresTestData.SeedUserAsync(seed);

            var first = new PhoneNumberBuilder()
                .WithOwner(userA.Id)
                .WithNumber($"71{Guid.NewGuid():N}"[..9])
                .AsDefault()
                .Build();
            var second = new PhoneNumberBuilder()
                .WithOwner(userA.Id)
                .WithNumber($"72{Guid.NewGuid():N}"[..9])
                .Build();
            var other = new PhoneNumberBuilder()
                .WithOwner(userB.Id)
                .WithNumber($"73{Guid.NewGuid():N}"[..9])
                .AsDefault()
                .Build();

            seed.PhoneNumbers.AddRange(first, second, other);
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);

            userAId = userA.Id;
            userBId = userB.Id;
            firstPhoneNumberId = first.Id;
            secondPhoneNumberId = second.Id;
            otherUsersPhoneNumberId = other.Id;
        }

        PhoneNumber? changed;
        await using (var db = _fixture.CreateContext())
        {
            changed = await new PhoneNumberRepository(db).ChangeDefaultAsync(userAId, secondPhoneNumberId, TestContext.Current.CancellationToken);
        }

        changed.Should().NotBeNull();
        changed!.Id.Should().Be(secondPhoneNumberId);
        changed.IsDefault.Should().BeTrue();

        await using var verify = _fixture.CreateContext();

        (await verify.PhoneNumbers.SingleAsync(p => p.Id == firstPhoneNumberId, cancellationToken: TestContext.Current.CancellationToken))
            .IsDefault.Should().BeFalse();
        (await verify.PhoneNumbers.SingleAsync(p => p.Id == secondPhoneNumberId, cancellationToken: TestContext.Current.CancellationToken))
            .IsDefault.Should().BeTrue();
        (await verify.PhoneNumbers.SingleAsync(p => p.Id == otherUsersPhoneNumberId, cancellationToken: TestContext.Current.CancellationToken))
            .IsDefault.Should().BeTrue();
        (await new PhoneNumberRepository(verify).GetDefaultAsync(userBId, TestContext.Current.CancellationToken))!
            .Id.Should().Be(otherUsersPhoneNumberId);
    }

    [Fact]
    public async Task Changing_to_a_phone_number_owned_by_someone_else_leaves_the_current_default_untouched()
    {
        Guid userAId;
        Guid currentDefaultId;
        Guid otherUsersPhoneNumberId;

        await using (var seed = _fixture.CreateContext())
        {
            var userA = await PostgresTestData.SeedUserAsync(seed);
            var userB = await PostgresTestData.SeedUserAsync(seed);

            var currentDefault = new PhoneNumberBuilder()
                .WithOwner(userA.Id)
                .WithNumber($"74{Guid.NewGuid():N}"[..9])
                .AsDefault()
                .Build();
            var otherUsersPhoneNumber = new PhoneNumberBuilder()
                .WithOwner(userB.Id)
                .WithNumber($"75{Guid.NewGuid():N}"[..9])
                .Build();

            seed.PhoneNumbers.AddRange(currentDefault, otherUsersPhoneNumber);
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);

            userAId = userA.Id;
            currentDefaultId = currentDefault.Id;
            otherUsersPhoneNumberId = otherUsersPhoneNumber.Id;
        }

        await using (var db = _fixture.CreateContext())
        {
            var result = await new PhoneNumberRepository(db).ChangeDefaultAsync(userAId, otherUsersPhoneNumberId, TestContext.Current.CancellationToken);
            result.Should().BeNull();
        }

        await using var verify = _fixture.CreateContext();
        var repository = new PhoneNumberRepository(verify);

        (await repository.GetDefaultAsync(userAId, TestContext.Current.CancellationToken))!.Id.Should().Be(currentDefaultId);
        (await verify.PhoneNumbers.SingleAsync(p => p.Id == currentDefaultId, cancellationToken: TestContext.Current.CancellationToken))
            .IsDefault.Should().BeTrue();
        (await verify.PhoneNumbers.SingleAsync(p => p.Id == otherUsersPhoneNumberId, cancellationToken: TestContext.Current.CancellationToken))
            .IsDefault.Should().BeFalse();
    }

    [Fact]
    public async Task Delete_soft_deletes_the_phone_number_and_hides_it_from_queries()
    {
        Guid userId;
        Guid phoneNumberId;

        await using (var seed = _fixture.CreateContext())
        {
            var user = await PostgresTestData.SeedUserAsync(seed);
            var phoneNumber = new PhoneNumberBuilder()
                .WithOwner(user.Id)
                .WithNumber($"76{Guid.NewGuid():N}"[..9])
                .Build();

            seed.PhoneNumbers.Add(phoneNumber);
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);

            userId = user.Id;
            phoneNumberId = phoneNumber.Id;

            var deleted = await new PhoneNumberRepository(seed).DeleteAsync(phoneNumberId, TestContext.Current.CancellationToken);
            deleted.Should().NotBeNull();
            deleted!.DeletedAt.Should().NotBeNull();
        }

        await using var db = _fixture.CreateContext();
        var repository = new PhoneNumberRepository(db);

        (await repository.GetByIdAsync(phoneNumberId, TestContext.Current.CancellationToken)).Should().BeNull();
        (await repository.GetAllAsync(userId, TestContext.Current.CancellationToken)).Should().BeEmpty();

        var row = await db.PhoneNumbers.IgnoreQueryFilters().SingleAsync(p => p.Id == phoneNumberId, cancellationToken: TestContext.Current.CancellationToken);
        row.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Get_default_returns_null_when_user_has_no_default()
    {
        Guid userId;

        await using (var seed = _fixture.CreateContext())
        {
            var user = await PostgresTestData.SeedUserAsync(seed);
            seed.PhoneNumbers.Add(new PhoneNumberBuilder()
                .WithOwner(user.Id)
                .WithNumber($"78{Guid.NewGuid():N}"[..9])
                .Build());
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);
            userId = user.Id;
        }

        await using var db = _fixture.CreateContext();
        (await new PhoneNumberRepository(db).GetDefaultAsync(userId, TestContext.Current.CancellationToken)).Should().BeNull();
    }
}
