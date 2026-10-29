using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using TestSupport.Builders;

namespace Infrastructure.Tests.Persistence;

[Collection(PostgresCollection.Name)]
public class AddressRepositoryTests
{
    private readonly PostgresFixture _fixture;

    public AddressRepositoryTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Add_and_read_round_trip()
    {
        Guid userId;
        Guid addressId;

        await using (var seed = _fixture.CreateContext())
        {
            var user = await PostgresTestData.SeedUserAsync(seed);
            var address = new AddressBuilder()
                .WithOwner(user.Id)
                .WithLabel("Home")
                .Build();

            var added = await new AddressRepository(seed).AddAsync(address);
            added.Should().NotBeNull();

            userId = user.Id;
            addressId = added!.Id;
        }

        await using var db = _fixture.CreateContext();
        var repository = new AddressRepository(db);

        var loaded = await repository.GetByIdAsync(addressId);
        loaded.Should().NotBeNull();
        loaded!.Label.Should().Be("Home");

        var all = await repository.GetAllAsync(userId);
        all.Should().ContainSingle(a => a.Id == addressId);

        (await repository.GetCountAsync(userId)).Should().Be(1);
    }

    [Fact]
    public async Task Changing_default_switches_the_previous_default_for_that_user_only()
    {
        Guid userAId;
        Guid userBId;
        Guid firstAddressId;
        Guid secondAddressId;
        Guid otherUsersAddressId;

        await using (var seed = _fixture.CreateContext())
        {
            var userA = await PostgresTestData.SeedUserAsync(seed);
            var userB = await PostgresTestData.SeedUserAsync(seed);

            var first = new AddressBuilder().WithOwner(userA.Id).WithLabel("Home").AsDefault().Build();
            var second = new AddressBuilder().WithOwner(userA.Id).WithLabel("Work").Build();
            var other = new AddressBuilder().WithOwner(userB.Id).WithLabel("Home").AsDefault().Build();

            seed.Addresses.AddRange(first, second, other);
            await seed.SaveChangesAsync();

            userAId = userA.Id;
            userBId = userB.Id;
            firstAddressId = first.Id;
            secondAddressId = second.Id;
            otherUsersAddressId = other.Id;
        }

        Address? changed;
        await using (var db = _fixture.CreateContext())
        {
            changed = await new AddressRepository(db).ChangeDefaultAsync(userAId, secondAddressId);
        }

        changed.Should().NotBeNull();
        changed!.Id.Should().Be(secondAddressId);
        changed.IsDefault.Should().BeTrue();

        await using var verify = _fixture.CreateContext();

        (await verify.Addresses.SingleAsync(a => a.Id == firstAddressId))
            .IsDefault.Should().BeFalse();
        (await verify.Addresses.SingleAsync(a => a.Id == secondAddressId))
            .IsDefault.Should().BeTrue();
        (await verify.Addresses.SingleAsync(a => a.Id == otherUsersAddressId))
            .IsDefault.Should().BeTrue();
        (await new AddressRepository(verify).GetDefaultAsync(userBId))!
            .Id.Should().Be(otherUsersAddressId);
    }

    [Fact]
    public async Task Changing_to_an_address_owned_by_someone_else_leaves_the_current_default_untouched()
    {
        Guid userAId;
        Guid currentDefaultId;
        Guid otherUsersAddressId;

        await using (var seed = _fixture.CreateContext())
        {
            var userA = await PostgresTestData.SeedUserAsync(seed);
            var userB = await PostgresTestData.SeedUserAsync(seed);

            var currentDefault = new AddressBuilder().WithOwner(userA.Id).AsDefault().Build();
            var otherUsersAddress = new AddressBuilder().WithOwner(userB.Id).Build();

            seed.Addresses.AddRange(currentDefault, otherUsersAddress);
            await seed.SaveChangesAsync();

            userAId = userA.Id;
            currentDefaultId = currentDefault.Id;
            otherUsersAddressId = otherUsersAddress.Id;
        }

        await using (var db = _fixture.CreateContext())
        {
            var result = await new AddressRepository(db).ChangeDefaultAsync(userAId, otherUsersAddressId);
            result.Should().BeNull();
        }

        await using var verify = _fixture.CreateContext();
        var repository = new AddressRepository(verify);

        (await repository.GetDefaultAsync(userAId))!.Id.Should().Be(currentDefaultId);
        (await verify.Addresses.SingleAsync(a => a.Id == currentDefaultId))
            .IsDefault.Should().BeTrue();
        (await verify.Addresses.SingleAsync(a => a.Id == otherUsersAddressId))
            .IsDefault.Should().BeFalse();
    }

    [Fact]
    public async Task Delete_soft_deletes_the_address_and_hides_it_from_queries()
    {
        Guid userId;
        Guid addressId;

        await using (var seed = _fixture.CreateContext())
        {
            var user = await PostgresTestData.SeedUserAsync(seed);
            var address = new AddressBuilder().WithOwner(user.Id).Build();

            seed.Addresses.Add(address);
            await seed.SaveChangesAsync();

            userId = user.Id;
            addressId = address.Id;

            var deleted = await new AddressRepository(seed).DeleteAsync(addressId);
            deleted.Should().NotBeNull();
            deleted!.DeletedAt.Should().NotBeNull();
        }

        await using var db = _fixture.CreateContext();
        var repository = new AddressRepository(db);

        (await repository.GetByIdAsync(addressId)).Should().BeNull();
        (await repository.GetAllAsync(userId)).Should().BeEmpty();

        var row = await db.Addresses.IgnoreQueryFilters().SingleAsync(a => a.Id == addressId);
        row.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Get_default_returns_null_when_user_has_no_default()
    {
        Guid userId;

        await using (var seed = _fixture.CreateContext())
        {
            var user = await PostgresTestData.SeedUserAsync(seed);
            seed.Addresses.Add(new AddressBuilder().WithOwner(user.Id).Build());
            await seed.SaveChangesAsync();
            userId = user.Id;
        }

        await using var db = _fixture.CreateContext();
        (await new AddressRepository(db).GetDefaultAsync(userId)).Should().BeNull();
    }
}
