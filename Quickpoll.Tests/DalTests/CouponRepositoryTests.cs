using DAL;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Quickpoll.Tests.DalTests;

public class CouponRepositoryTests
{
    // Each call creates a context connected to an in-memory database.
    // Same dbName = same database, so two contexts can "see" each other's saved data.
    private static SurveyDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<SurveyDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new SurveyDbContext(options);
    }

    private static Coupon NewCoupon(string description = "10% off") => new Coupon
    {
        Description = description,
        Image = "coupon.jpg",
        FileToDownload = "coupon.pdf"
    };

    [Fact]
    public async Task AddAsync_SavesCoupon_AndAssignsId()
    {
        var dbName = Guid.NewGuid().ToString();
        var repo = new CouponRepository(CreateContext(dbName));

        var added = await repo.AddAsync(NewCoupon());

        Assert.True(added.Id > 0);
        using var verifyContext = CreateContext(dbName);
        Assert.Equal(1, await verifyContext.Coupons.CountAsync());
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsCoupon()
    {
        var dbName = Guid.NewGuid().ToString();
        var repo = new CouponRepository(CreateContext(dbName));
        var added = await repo.AddAsync(NewCoupon("find me"));

        var result = await repo.GetByIdAsync(added.Id);

        Assert.NotNull(result);
        Assert.Equal("find me", result!.Description);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        var repo = new CouponRepository(CreateContext(Guid.NewGuid().ToString()));

        var result = await repo.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_RemovesCouponAndReturnsTrue()
    {
        var dbName = Guid.NewGuid().ToString();
        var repo = new CouponRepository(CreateContext(dbName));
        var added = await repo.AddAsync(NewCoupon());

        var deleted = await repo.DeleteAsync(added.Id);

        Assert.True(deleted);
        using var verifyContext = CreateContext(dbName);
        Assert.Equal(0, await verifyContext.Coupons.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        var repo = new CouponRepository(CreateContext(Guid.NewGuid().ToString()));

        var deleted = await repo.DeleteAsync(999);

        Assert.False(deleted);
    }
    [Fact]
    public async Task UpdateAsync_WhenExists_ChangesDescription()
    {
        var dbName = Guid.NewGuid().ToString();
        var repo = new CouponRepository(CreateContext(dbName));
        var added = await repo.AddAsync(NewCoupon("old description"));
        var result= await repo.UpdateAsync(new Coupon
        {
            Id = added.Id,
            Description = "new description",
            Image = added.Image,
            FileToDownload = added.FileToDownload
        });
        Assert.Equal("new description", result!.Description);
        
    }
}