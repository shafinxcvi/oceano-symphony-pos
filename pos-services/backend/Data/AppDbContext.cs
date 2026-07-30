using Microsoft.EntityFrameworkCore;
using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Modifier> Modifiers => Set<Modifier>();
    public DbSet<ModifierOption> ModifierOptions => Set<ModifierOption>();
    public DbSet<MenuAvailability> MenuAvailabilities => Set<MenuAvailability>();
    public DbSet<RestaurantTable> RestaurantTables => Set<RestaurantTable>();
    public DbSet<TableTransfer> TableTransfers => Set<TableTransfer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderModifier> OrderModifiers => Set<OrderModifier>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<KitchenTicket> KitchenTickets => Set<KitchenTicket>();
    public DbSet<KitchenTicketItem> KitchenTicketItems => Set<KitchenTicketItem>();
    public DbSet<PreparationLog> PreparationLogs => Set<PreparationLog>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<SplitBill> SplitBills => Set<SplitBill>();
    public DbSet<Discount> Discounts => Set<Discount>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ManagerOverride> ManagerOverrides => Set<ManagerOverride>();
    public DbSet<DailyClosing> DailyClosings => Set<DailyClosing>();
    public DbSet<SalesSummary> SalesSummaries => Set<SalesSummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.FullName)
            .IsUnique();

        modelBuilder.Entity<UserSession>()
            .HasOne(s => s.User)
            .WithMany(u => u.Sessions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MenuItem>()
            .HasOne(m => m.Category)
            .WithMany(c => c.MenuItems)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Modifier>()
            .HasOne(m => m.MenuItem)
            .WithMany(mi => mi.Modifiers)
            .HasForeignKey(m => m.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ModifierOption>()
            .HasOne(o => o.Modifier)
            .WithMany(m => m.Options)
            .HasForeignKey(o => o.ModifierId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Table)
            .WithMany(t => t.Orders)
            .HasForeignKey(o => o.TableId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.CreatedBy)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.MenuItem)
            .WithMany(m => m.OrderItems)
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderModifier>()
            .HasOne(om => om.OrderItem)
            .WithMany(oi => oi.Modifiers)
            .HasForeignKey(om => om.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderModifier>()
            .HasOne(om => om.ModifierOption)
            .WithMany(mo => mo.OrderModifiers)
            .HasForeignKey(om => om.ModifierOptionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderStatusHistory>()
            .HasOne(h => h.Order)
            .WithMany(o => o.StatusHistory)
            .HasForeignKey(h => h.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<KitchenTicket>()
            .HasOne(kt => kt.Order)
            .WithMany(o => o.KitchenTickets)
            .HasForeignKey(kt => kt.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<KitchenTicketItem>()
            .HasOne(kti => kti.KitchenTicket)
            .WithMany(kt => kt.Items)
            .HasForeignKey(kti => kti.KitchenTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PreparationLog>()
            .HasOne(pl => pl.KitchenTicket)
            .WithMany(kt => kt.PreparationLogs)
            .HasForeignKey(pl => pl.KitchenTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Receipt>()
            .HasOne(r => r.Payment)
            .WithMany(p => p.Receipts)
            .HasForeignKey(r => r.PaymentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SplitBill>()
            .HasOne(sb => sb.Order)
            .WithMany()
            .HasForeignKey(sb => sb.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Discount>()
            .HasOne(d => d.Order)
            .WithMany()
            .HasForeignKey(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ManagerOverride>()
            .HasOne(mo => mo.Order)
            .WithMany()
            .HasForeignKey(mo => mo.OrderId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<TableTransfer>()
            .HasOne(t => t.FromTable)
            .WithMany()
            .HasForeignKey(t => t.FromTableId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TableTransfer>()
            .HasOne(t => t.ToTable)
            .WithMany()
            .HasForeignKey(t => t.ToTableId)
            .OnDelete(DeleteBehavior.Restrict);

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Admin", Pin = BCrypt.Net.BCrypt.HashPassword("1234"), Role = UserRole.Admin, IsActive = true },
            new User { Id = 2, FullName = "Manager", Pin = BCrypt.Net.BCrypt.HashPassword("1234"), Role = UserRole.Manager, IsActive = true },
            new User { Id = 3, FullName = "Cashier", Pin = BCrypt.Net.BCrypt.HashPassword("1234"), Role = UserRole.Cashier, IsActive = true },
            new User { Id = 4, FullName = "Farhan Islam Shafin", Pin = BCrypt.Net.BCrypt.HashPassword("2003"), Role = UserRole.Waiter, IsActive = true },
            new User { Id = 5, FullName = "Kitchen", Pin = BCrypt.Net.BCrypt.HashPassword("1234"), Role = UserRole.Kitchen, IsActive = true },
            new User { Id = 6, FullName = "Bartender", Pin = BCrypt.Net.BCrypt.HashPassword("1234"), Role = UserRole.Bartender, IsActive = true },
            new User { Id = 7, FullName = "Juice Bar", Pin = BCrypt.Net.BCrypt.HashPassword("1234"), Role = UserRole.JuiceBar, IsActive = true }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Drinks", SortOrder = 1 },
            new Category { Id = 2, Name = "Juice", SortOrder = 2 },
            new Category { Id = 3, Name = "Breakfast", SortOrder = 3 },
            new Category { Id = 4, Name = "Lunch", SortOrder = 4 },
            new Category { Id = 5, Name = "Grill", SortOrder = 5 },
            new Category { Id = 6, Name = "Pizza", SortOrder = 6 },
            new Category { Id = 7, Name = "Appetiser", SortOrder = 7 },
            new Category { Id = 8, Name = "Pastry", SortOrder = 8 },
            new Category { Id = 9, Name = "Mocktail", SortOrder = 9 },
            new Category { Id = 10, Name = "Cocktail", SortOrder = 10 },
            new Category { Id = 11, Name = "Draught", SortOrder = 11 },
            new Category { Id = 12, Name = "Wine / Spirits", SortOrder = 12 }
        );

        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, Name = "Espresso (Hot)", Price = 9.00m, CategoryId = 1, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 2, Name = "Americano", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 3, Name = "Matcha", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 4, Name = "Chocolate", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 5, Name = "Elder Flower Americano (Cold)", Price = 15.00m, CategoryId = 1, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 6, Name = "Flavoured Chocolate", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 7, Name = "Tea", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 8, Name = "Cappuccino", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 9, Name = "Latte", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 10, Name = "Flavoured Latte", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 11, Name = "Coca Cola", Price = 9.00m, CategoryId = 1, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 12, Name = "Sprite", Price = 9.50m, CategoryId = 1, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 13, Name = "Kombucha Mulberry", Price = 20.00m, CategoryId = 1, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 14, Name = "Kombucha Pink Guava", Price = 20.00m, CategoryId = 1, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 15, Name = "Acqua Panna Still Water 0.5L", Price = 14.00m, CategoryId = 1, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 16, Name = "Acqua Panna Still Water 1.0L", Price = 22.00m, CategoryId = 1, IsAvailable = true, SortOrder = 16 },
            new MenuItem { Id = 17, Name = "San Pellegrino Sparkling Water 1.0L", Price = 22.00m, CategoryId = 1, IsAvailable = true, SortOrder = 17 },
            new MenuItem { Id = 18, Name = "Add On Milk", Price = 3.00m, CategoryId = 1, IsAvailable = true, SortOrder = 18 },
            new MenuItem { Id = 19, Name = "Flat White", Price = 14.00m, CategoryId = 1, IsAvailable = true, SortOrder = 19 },
            new MenuItem { Id = 20, Name = "Mocha", Price = 0m, CategoryId = 1, IsAvailable = true, SortOrder = 20 },
            new MenuItem { Id = 21, Name = "Avocado Molasses Sugar Milk Shake", Price = 20.00m, CategoryId = 1, IsAvailable = true, SortOrder = 21 },
            new MenuItem { Id = 22, Name = "Kombucha Passion Fruit", Price = 20.00m, CategoryId = 1, IsAvailable = true, SortOrder = 22 },
            new MenuItem { Id = 23, Name = "Coconut", Price = 15.00m, CategoryId = 2, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 24, Name = "Watermelon Juice", Price = 15.00m, CategoryId = 2, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 25, Name = "Apple Juice", Price = 15.00m, CategoryId = 2, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 26, Name = "Carrot Milk", Price = 15.00m, CategoryId = 2, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 27, Name = "Orange Juice", Price = 15.00m, CategoryId = 2, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 28, Name = "Osmanthus Orange", Price = 17.00m, CategoryId = 2, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 29, Name = "Honey Lemon (Hot)", Price = 15.00m, CategoryId = 2, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 30, Name = "Honey Lemon (Cold)", Price = 15.00m, CategoryId = 2, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 31, Name = "Elder Flower Honey Lemon (Cold)", Price = 17.00m, CategoryId = 2, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 32, Name = "Avocado Toast", Price = 35.00m, CategoryId = 3, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 33, Name = "Add On Egg", Price = 4.00m, CategoryId = 3, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 34, Name = "Shashuka", Price = 34.00m, CategoryId = 3, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 35, Name = "Big Breakfast", Price = 45.00m, CategoryId = 3, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 36, Name = "Egg Florentine", Price = 35.00m, CategoryId = 3, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 37, Name = "Egg Benedict", Price = 42.00m, CategoryId = 3, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 38, Name = "Fried Egg Salmon Toast", Price = 38.00m, CategoryId = 3, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 39, Name = "Pancake", Price = 24.00m, CategoryId = 3, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 40, Name = "Add On Toast", Price = 5.00m, CategoryId = 3, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 41, Name = "Add On Avocado", Price = 6.00m, CategoryId = 3, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 42, Name = "Spice 'N' Bite Burger with Fries", Price = 0m, CategoryId = 4, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 43, Name = "Australian Beef Burger", Price = 42.00m, CategoryId = 4, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 44, Name = "Mahi-Mahi Delight", Price = 43.00m, CategoryId = 4, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 45, Name = "Andaman's Catch", Price = 45.00m, CategoryId = 4, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 46, Name = "Tomyam Soup with Mix Fried Rice", Price = 45.00m, CategoryId = 4, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 47, Name = "Garlic/Kam Pung Fried Rice", Price = 35.00m, CategoryId = 4, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 48, Name = "Grilled Duck with Beetroot Sauce", Price = 45.00m, CategoryId = 4, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 49, Name = "Lamb Shank Stew", Price = 62.00m, CategoryId = 4, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 50, Name = "Lamb Kleftiko", Price = 89.00m, CategoryId = 4, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 51, Name = "Arabian Night Lamb", Price = 128.00m, CategoryId = 4, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 52, Name = "Australian Black Angus Ribeye", Price = 115.00m, CategoryId = 4, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 53, Name = "Caesar Salad", Price = 28.00m, CategoryId = 4, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 54, Name = "Crystalline Ice Plant", Price = 25.00m, CategoryId = 4, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 55, Name = "Aglio Olio Spaghetti", Price = 28.00m, CategoryId = 4, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 56, Name = "Fussy Pesto Spaghetti", Price = 30.00m, CategoryId = 4, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 57, Name = "Tomyam Carbonara Spaghetti", Price = 48.00m, CategoryId = 4, IsAvailable = true, SortOrder = 16 },
            new MenuItem { Id = 58, Name = "Vege Delight with Fried Rice", Price = 33.00m, CategoryId = 4, IsAvailable = true, SortOrder = 17 },
            new MenuItem { Id = 59, Name = "Pesto Fried Rice", Price = 28.00m, CategoryId = 4, IsAvailable = true, SortOrder = 18 },
            new MenuItem { Id = 60, Name = "Carbonara Italiano Spaghetti", Price = 33.00m, CategoryId = 4, IsAvailable = true, SortOrder = 19 },
            new MenuItem { Id = 61, Name = "Pineapple Fried Rice", Price = 35.00m, CategoryId = 4, IsAvailable = true, SortOrder = 20 },
            new MenuItem { Id = 62, Name = "Spicy Prawn Spaghetti", Price = 48.00m, CategoryId = 4, IsAvailable = true, SortOrder = 21 },
            new MenuItem { Id = 63, Name = "Mexican Crepe with Fried Red Snapper", Price = 38.00m, CategoryId = 4, IsAvailable = true, SortOrder = 22 },
            new MenuItem { Id = 64, Name = "Lemon Butter Garlic Spaghetti", Price = 48.00m, CategoryId = 4, IsAvailable = true, SortOrder = 23 },
            new MenuItem { Id = 65, Name = "Grilled Platter", Price = 148.00m, CategoryId = 5, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 66, Name = "Angus Beef Skewers x 2", Price = 39.00m, CategoryId = 5, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 67, Name = "Alder-Spring Grilled Lamb Rack", Price = 320.00m, CategoryId = 5, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 68, Name = "Grill Prawn", Price = 39.00m, CategoryId = 5, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 69, Name = "Jumbo Mixed Grilled Platter", Price = 298.00m, CategoryId = 5, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 70, Name = "Grill Salmon with Grilled Vegetables", Price = 43.00m, CategoryId = 5, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 71, Name = "Kampung Grilled Octopus", Price = 24.00m, CategoryId = 5, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 72, Name = "Kampung Grilled King Squid", Price = 45.00m, CategoryId = 5, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 73, Name = "BBQ Chicken Wings x 6 pcs", Price = 25.00m, CategoryId = 5, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 74, Name = "Kampung Grilled Red Snapper", Price = 55.00m, CategoryId = 5, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 75, Name = "Chicken Skewers x 3", Price = 29.00m, CategoryId = 5, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 76, Name = "Grill Lamb with Grilled Vegetables", Price = 79.00m, CategoryId = 5, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 77, Name = "Korean Grilled Chicken", Price = 33.00m, CategoryId = 5, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 78, Name = "Steak with Grilled Vegetables", Price = 110.00m, CategoryId = 5, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 79, Name = "Mixed Skewers", Price = 33.00m, CategoryId = 5, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 80, Name = "Margherita Pizza", Price = 42.00m, CategoryId = 6, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 81, Name = "The Signature Satay Kampung Pizza", Price = 46.00m, CategoryId = 6, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 82, Name = "Chicken Lugu Pizza", Price = 49.00m, CategoryId = 6, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 83, Name = "Seafood Pizza", Price = 60.00m, CategoryId = 6, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 84, Name = "Aussie Beef Pizza", Price = 62.00m, CategoryId = 6, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 85, Name = "Live Oyster", Price = 0m, CategoryId = 7, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 86, Name = "Sausage Platter", Price = 32.00m, CategoryId = 7, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 87, Name = "Add On Sambal", Price = 3.00m, CategoryId = 7, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 88, Name = "Cheesy Fries", Price = 25.00m, CategoryId = 7, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 89, Name = "Squid Rings", Price = 23.00m, CategoryId = 7, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 90, Name = "Take Away Container", Price = 2.00m, CategoryId = 7, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 91, Name = "Cheesy Wedges", Price = 25.00m, CategoryId = 7, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 92, Name = "Fish Skin with Chicken Floss", Price = 24.00m, CategoryId = 7, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 93, Name = "Truffle Fries", Price = 26.00m, CategoryId = 7, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 94, Name = "Edamame", Price = 21.00m, CategoryId = 7, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 95, Name = "Cajun Ebi Karaage", Price = 22.00m, CategoryId = 7, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 96, Name = "Hot and Spicy Corn Ribs", Price = 29.00m, CategoryId = 7, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 97, Name = "Seaweed Ebi Karaage", Price = 25.00m, CategoryId = 7, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 98, Name = "Corn Ribs", Price = 29.00m, CategoryId = 7, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 99, Name = "Fried Chicken Wing", Price = 25.00m, CategoryId = 7, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 100, Name = "Add On Butter", Price = 2.00m, CategoryId = 7, IsAvailable = true, SortOrder = 16 },
            new MenuItem { Id = 101, Name = "Satay", Price = 27.00m, CategoryId = 7, IsAvailable = true, SortOrder = 17 },
            new MenuItem { Id = 102, Name = "Add On Parmesan Cheese Powder", Price = 3.00m, CategoryId = 7, IsAvailable = true, SortOrder = 18 },
            new MenuItem { Id = 103, Name = "Red Velvet Cake", Price = 25.00m, CategoryId = 8, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 104, Name = "Single Scoop Ice-Cream", Price = 16.00m, CategoryId = 8, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 105, Name = "Add On Butter", Price = 2.00m, CategoryId = 8, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 106, Name = "Matcha Cheese Filled Cake", Price = 21.00m, CategoryId = 8, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 107, Name = "Belgian Chocolate Crepe Cake", Price = 0m, CategoryId = 8, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 108, Name = "New York Cheese Cake", Price = 27.00m, CategoryId = 8, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 109, Name = "Ondeh-Ondeh Burnt Cheese Cake", Price = 24.00m, CategoryId = 8, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 110, Name = "Chocolate Burnt Cheese Cake", Price = 22.00m, CategoryId = 8, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 111, Name = "Tiramisu", Price = 25.00m, CategoryId = 8, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 112, Name = "Strawberry Matcha Crepe", Price = 22.00m, CategoryId = 8, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 113, Name = "Original Burnt Cheese Cake", Price = 22.00m, CategoryId = 8, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 114, Name = "Blueberry Yam Cheese", Price = 22.00m, CategoryId = 8, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 115, Name = "Chocolate Hazelnut Praline", Price = 26.00m, CategoryId = 8, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 116, Name = "Heavenly Waffle Sundae", Price = 36.00m, CategoryId = 8, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 117, Name = "Bananarama Delight", Price = 33.00m, CategoryId = 8, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 118, Name = "Virgin Mojito", Price = 20.00m, CategoryId = 9, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 119, Name = "Virgin Strawberry Mojito", Price = 20.00m, CategoryId = 9, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 120, Name = "Virgin Pina Colada", Price = 20.00m, CategoryId = 9, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 121, Name = "Virgin Margarita", Price = 20.00m, CategoryId = 9, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 122, Name = "Virgin Strawberry Margarita", Price = 20.00m, CategoryId = 9, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 123, Name = "Single Shot", Price = 23.00m, CategoryId = 9, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 124, Name = "Tray of 6", Price = 120.00m, CategoryId = 9, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 125, Name = "Vodka Btl", Price = 350.00m, CategoryId = 9, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 126, Name = "Bacardi Btl", Price = 350.00m, CategoryId = 9, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 127, Name = "Bombay Gin (bottle) 750ml", Price = 420.00m, CategoryId = 9, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 128, Name = "Aperol Sour", Price = 39.00m, CategoryId = 10, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 129, Name = "Aperol Negroni", Price = 44.00m, CategoryId = 10, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 130, Name = "Aperol Spritzer", Price = 34.00m, CategoryId = 10, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 131, Name = "Bloody Mary", Price = 44.00m, CategoryId = 10, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 132, Name = "Long Island Iced Tea", Price = 50.00m, CategoryId = 10, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 133, Name = "Malibu Bay", Price = 50.00m, CategoryId = 10, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 134, Name = "Martini (Lychee)", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 135, Name = "Martini", Price = 40.00m, CategoryId = 10, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 136, Name = "Martini (Peach)", Price = 40.00m, CategoryId = 10, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 137, Name = "Cosmopolitan", Price = 50.00m, CategoryId = 10, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 138, Name = "Daiquiri", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 139, Name = "Espresso Martini", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 140, Name = "Mojito", Price = 42.00m, CategoryId = 10, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 141, Name = "Mojito (Strawberry)", Price = 46.00m, CategoryId = 10, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 142, Name = "Gin and Tonic", Price = 29.00m, CategoryId = 10, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 143, Name = "Singapore Sling", Price = 30.00m, CategoryId = 10, IsAvailable = true, SortOrder = 16 },
            new MenuItem { Id = 144, Name = "Mind Eraser", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 17 },
            new MenuItem { Id = 145, Name = "Negroni", Price = 40.00m, CategoryId = 10, IsAvailable = true, SortOrder = 18 },
            new MenuItem { Id = 146, Name = "Oceano Breeze", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 19 },
            new MenuItem { Id = 147, Name = "Old Fashioned", Price = 50.00m, CategoryId = 10, IsAvailable = true, SortOrder = 20 },
            new MenuItem { Id = 148, Name = "Margarita", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 21 },
            new MenuItem { Id = 149, Name = "Pina Colada", Price = 48.00m, CategoryId = 10, IsAvailable = true, SortOrder = 22 },
            new MenuItem { Id = 150, Name = "Strawberry Daiquiri", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 23 },
            new MenuItem { Id = 151, Name = "Strawberry Margarita", Price = 45.00m, CategoryId = 10, IsAvailable = true, SortOrder = 24 },
            new MenuItem { Id = 152, Name = "Symphony Sangria", Price = 30.00m, CategoryId = 10, IsAvailable = true, SortOrder = 25 },
            new MenuItem { Id = 153, Name = "Tequila Sunrise", Price = 36.00m, CategoryId = 10, IsAvailable = true, SortOrder = 26 },
            new MenuItem { Id = 154, Name = "Whiskey Sour", Price = 50.00m, CategoryId = 10, IsAvailable = true, SortOrder = 27 },
            new MenuItem { Id = 155, Name = "Screwdriver", Price = 35.00m, CategoryId = 10, IsAvailable = true, SortOrder = 28 },
            new MenuItem { Id = 156, Name = "Rainbow Paradise", Price = 50.00m, CategoryId = 10, IsAvailable = true, SortOrder = 29 },
            new MenuItem { Id = 157, Name = "Oceano Symphony", Price = 54.00m, CategoryId = 10, IsAvailable = true, SortOrder = 30 },
            new MenuItem { Id = 158, Name = "Sex on the Beach", Price = 50.00m, CategoryId = 10, IsAvailable = true, SortOrder = 31 },
            new MenuItem { Id = 159, Name = "Midori Sour", Price = 47.00m, CategoryId = 10, IsAvailable = true, SortOrder = 32 },
            new MenuItem { Id = 160, Name = "Carlsberg Draught – 1 Glass", Price = 21.00m, CategoryId = 11, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 161, Name = "Carlsberg Draught – 1 Pint", Price = 31.00m, CategoryId = 11, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 162, Name = "Carlsberg Draught – 3 Glass Set", Price = 55.00m, CategoryId = 11, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 163, Name = "Carlsberg Draught – 10 Glass Set", Price = 179.00m, CategoryId = 11, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 164, Name = "Sapporo Draught – 1 Glass", Price = 26.00m, CategoryId = 11, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 165, Name = "Sapporo Draught – 1 Pint", Price = 42.00m, CategoryId = 11, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 166, Name = "Sapporo Draught – 3 Glass Set", Price = 64.00m, CategoryId = 11, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 167, Name = "Sapporo Draught – 10 Glass Set", Price = 198.00m, CategoryId = 11, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 168, Name = "Connors Draught – 1 Glass", Price = 24.00m, CategoryId = 11, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 169, Name = "Connors Draught – 1 Pint", Price = 39.00m, CategoryId = 11, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 170, Name = "Connors Draught – 3 Glass Set", Price = 61.00m, CategoryId = 11, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 171, Name = "Connors Draught – 10 Glass Set", Price = 188.00m, CategoryId = 11, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 172, Name = "1664 Blanc – 1 Glass", Price = 26.00m, CategoryId = 11, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 173, Name = "1664 Blanc – 1 Pint", Price = 42.00m, CategoryId = 11, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 174, Name = "1664 Blanc – 3 Glass Set", Price = 64.00m, CategoryId = 11, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 175, Name = "1664 Blanc – 10 Glass Set", Price = 198.00m, CategoryId = 11, IsAvailable = true, SortOrder = 16 },
            new MenuItem { Id = 176, Name = "Hennessy VSOP", Price = 35.00m, CategoryId = 12, IsAvailable = true, SortOrder = 1 },
            new MenuItem { Id = 177, Name = "Liquor Corkage", Price = 100.00m, CategoryId = 12, IsAvailable = true, SortOrder = 2 },
            new MenuItem { Id = 178, Name = "Singleton 8 Yrs Old", Price = 60.00m, CategoryId = 12, IsAvailable = true, SortOrder = 3 },
            new MenuItem { Id = 179, Name = "Corkage Soft Drink", Price = 5.00m, CategoryId = 12, IsAvailable = true, SortOrder = 4 },
            new MenuItem { Id = 180, Name = "JW Blue Label", Price = 90.00m, CategoryId = 12, IsAvailable = true, SortOrder = 5 },
            new MenuItem { Id = 181, Name = "Moët & Chandon Nectar Impérial", Price = 535.00m, CategoryId = 12, IsAvailable = true, SortOrder = 6 },
            new MenuItem { Id = 182, Name = "Barone Ricasoli Antico Feudo della Trap", Price = 220.00m, CategoryId = 12, IsAvailable = true, SortOrder = 7 },
            new MenuItem { Id = 183, Name = "Cono Sur Bicicleta Reserva Cabernet Sauvignon", Price = 138.00m, CategoryId = 12, IsAvailable = true, SortOrder = 8 },
            new MenuItem { Id = 184, Name = "Cono Sur Bicicleta Reserva Chardonnay", Price = 138.00m, CategoryId = 12, IsAvailable = true, SortOrder = 9 },
            new MenuItem { Id = 185, Name = "Trapiche Malbec", Price = 148.00m, CategoryId = 12, IsAvailable = true, SortOrder = 10 },
            new MenuItem { Id = 186, Name = "Vina Pomal", Price = 220.00m, CategoryId = 12, IsAvailable = true, SortOrder = 11 },
            new MenuItem { Id = 187, Name = "Chateau de Brandey", Price = 168.00m, CategoryId = 12, IsAvailable = true, SortOrder = 12 },
            new MenuItem { Id = 188, Name = "Marque de Caceres Cava Brut", Price = 409.00m, CategoryId = 12, IsAvailable = true, SortOrder = 13 },
            new MenuItem { Id = 189, Name = "Dr Loosen Riesling", Price = 168.00m, CategoryId = 12, IsAvailable = true, SortOrder = 14 },
            new MenuItem { Id = 190, Name = "Las Campanas Reserva", Price = 209.00m, CategoryId = 12, IsAvailable = true, SortOrder = 15 },
            new MenuItem { Id = 191, Name = "Broquel Trapiche Malbec", Price = 209.00m, CategoryId = 12, IsAvailable = true, SortOrder = 16 },
            new MenuItem { Id = 192, Name = "Finca El Origen", Price = 188.00m, CategoryId = 12, IsAvailable = true, SortOrder = 17 },
            new MenuItem { Id = 193, Name = "Villa Maria Private Bin Sauvignon Blanc", Price = 220.00m, CategoryId = 12, IsAvailable = true, SortOrder = 18 },
            new MenuItem { Id = 194, Name = "Chevalier Blanc de Blancs Brut", Price = 419.00m, CategoryId = 12, IsAvailable = true, SortOrder = 19 },
            new MenuItem { Id = 195, Name = "Bremerton Selkirk", Price = 289.00m, CategoryId = 12, IsAvailable = true, SortOrder = 20 },
            new MenuItem { Id = 196, Name = "Bremerton Tamblyn", Price = 289.00m, CategoryId = 12, IsAvailable = true, SortOrder = 21 },
            new MenuItem { Id = 197, Name = "Singleton 15 Years", Price = 868.00m, CategoryId = 12, IsAvailable = true, SortOrder = 22 },
            new MenuItem { Id = 198, Name = "House Pour – Chile White", Price = 29.00m, CategoryId = 12, IsAvailable = true, SortOrder = 23 },
            new MenuItem { Id = 199, Name = "House Pour – Chile Red", Price = 26.00m, CategoryId = 12, IsAvailable = true, SortOrder = 24 },
            new MenuItem { Id = 200, Name = "Torbreck Woodcutter's Shiraz", Price = 289.00m, CategoryId = 12, IsAvailable = true, SortOrder = 25 },
            new MenuItem { Id = 201, Name = "Wine Corkage", Price = 50.00m, CategoryId = 12, IsAvailable = true, SortOrder = 26 },
            new MenuItem { Id = 202, Name = "Jack Daniels", Price = 36.00m, CategoryId = 12, IsAvailable = true, SortOrder = 27 }
        );

        SeedTables(modelBuilder);
    }

    private void SeedTables(ModelBuilder modelBuilder)
    {
        int id = 1;
        var t = new List<RestaurantTable>();

        // ══════ SECTION: Indoor Section ══════
        t.Add(new RestaurantTable { Id = id++, Name = "Indoor 1", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Indoor 2", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Indoor 3", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Indoor 4", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Indoor 5", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Indoor 6", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Indoor 7", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "O1", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "O2", Section = "Indoor Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Ocean Bar", Section = "Indoor Section", Area = null, Capacity = 6 });
        t.Add(new RestaurantTable { Id = id++, Name = "Fireplace", Section = "Indoor Section", Area = null, Capacity = 6 });

        // ══════ SECTION: Terrace Section ══════
        t.Add(new RestaurantTable { Id = id++, Name = "Terrace Area", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "TER SOFA", Section = "Terrace Section", Area = null, Capacity = 8 });
        t.Add(new RestaurantTable { Id = id++, Name = "TER BARREL", Section = "Terrace Section", Area = null, Capacity = 6 });
        t.Add(new RestaurantTable { Id = id++, Name = "Terrace 1", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Terrace 2", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Terrace 3", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ENT ROCK", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Frangi 1", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Frangi 2", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Seaview 1", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Seaview 2", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Garden 1", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Garden 3", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Garden 4", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Garden 5", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "O3", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "O4", Section = "Terrace Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Entrance", Section = "Terrace Section", Area = null, Capacity = 2 });

        // ══════ SECTION: Nature Section ══════
        // AREA: General
        t.Add(new RestaurantTable { Id = id++, Name = "LIVE BAND", Section = "Nature Section", Area = "General", Capacity = 8 });
        t.Add(new RestaurantTable { Id = id++, Name = "CORNER", Section = "Nature Section", Area = "General", Capacity = 6 });
        t.Add(new RestaurantTable { Id = id++, Name = "WHITE 1", Section = "Nature Section", Area = "General", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "WHITE 2", Section = "Nature Section", Area = "General", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "COCONUT 1", Section = "Nature Section", Area = "General", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "COCONUT 2", Section = "Nature Section", Area = "General", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "COCONUT 3", Section = "Nature Section", Area = "General", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "SHIP BARREL", Section = "Nature Section", Area = "Ship Area", Capacity = 6 });
        t.Add(new RestaurantTable { Id = id++, Name = "SHIP", Section = "Nature Section", Area = "Ship Area", Capacity = 8 });
        t.Add(new RestaurantTable { Id = id++, Name = "SHIP 1", Section = "Nature Section", Area = "Ship Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "SHIP 2", Section = "Nature Section", Area = "Ship Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "O5", Section = "Nature Section", Area = "General", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "O6", Section = "Nature Section", Area = "General", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "O7", Section = "Nature Section", Area = "General", Capacity = 4 });
        // AREA: Tree Area
        t.Add(new RestaurantTable { Id = id++, Name = "Tree", Section = "Nature Section", Area = "Tree Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 0", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 1", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 2", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 3", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 4", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 5", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 6", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 7", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 8", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree 9", Section = "Nature Section", Area = "Tree Area", Capacity = 2 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree Sofa", Section = "Nature Section", Area = "Tree Area", Capacity = 8 });
        t.Add(new RestaurantTable { Id = id++, Name = "Tree Barrel", Section = "Nature Section", Area = "Tree Area", Capacity = 6 });
        // AREA: Canopy Area
        t.Add(new RestaurantTable { Id = id++, Name = "Cano Barrel", Section = "Nature Section", Area = "Canopy Area", Capacity = 6 });
        t.Add(new RestaurantTable { Id = id++, Name = "Canopy 1", Section = "Nature Section", Area = "Canopy Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Canopy 2", Section = "Nature Section", Area = "Canopy Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Canopy 3", Section = "Nature Section", Area = "Canopy Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Canopy 4", Section = "Nature Section", Area = "Canopy Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Canopy 5", Section = "Nature Section", Area = "Canopy Area", Capacity = 4 });
        // AREA: Relax Area
        t.Add(new RestaurantTable { Id = id++, Name = "Relax 1", Section = "Nature Section", Area = "Relax Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Relax 2", Section = "Nature Section", Area = "Relax Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Relax 3", Section = "Nature Section", Area = "Relax Area", Capacity = 4 });
        // AREA: Seaview Area
        t.Add(new RestaurantTable { Id = id++, Name = "Seaview 3", Section = "Nature Section", Area = "Seaview Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Seaview 4", Section = "Nature Section", Area = "Seaview Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Seaview 5", Section = "Nature Section", Area = "Seaview Area", Capacity = 4 });
        // AREA: Grill Area
        t.Add(new RestaurantTable { Id = id++, Name = "Grill 1", Section = "Nature Section", Area = "Grill Area", Capacity = 6 });
        // AREA: Platform Area
        t.Add(new RestaurantTable { Id = id++, Name = "Platform 1", Section = "Nature Section", Area = "Platform Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Platform 2", Section = "Nature Section", Area = "Platform Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "Platform 3", Section = "Nature Section", Area = "Platform Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "PF Barrel 1", Section = "Nature Section", Area = "Platform Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "PF Barrel 2", Section = "Nature Section", Area = "Platform Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "PF Barrel 3", Section = "Nature Section", Area = "Platform Area", Capacity = 4 });

        // ══════ SECTION: Rock Section ══════
        // AREA: Rock
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK", Section = "Nature Section", Area = "Rock", Capacity = 6 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK 1", Section = "Nature Section", Area = "Rock", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK 2", Section = "Nature Section", Area = "Rock", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK 3", Section = "Nature Section", Area = "Rock", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK 4", Section = "Nature Section", Area = "Rock", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK 5", Section = "Nature Section", Area = "Rock", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK 6", Section = "Nature Section", Area = "Rock", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK BAR 2", Section = "Nature Section", Area = "Rock", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "ROCK BARREL", Section = "Nature Section", Area = "Rock", Capacity = 6 });

        t.Add(new RestaurantTable { Id = id++, Name = "YARD 1", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD 2", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD 3", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD 4", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD 5", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD 6", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD 7", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD 8", Section = "Nature Section", Area = "Yard Area", Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "YARD BARREL", Section = "Nature Section", Area = "Yard Area", Capacity = 6 });

        // ══════ SECTION: Grill's Bar Section ══════
        t.Add(new RestaurantTable { Id = id++, Name = "G YARD 1", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "G YARD 2", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILL ROCK 1", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILL ROCK 2", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILL ROCK 3", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILL BAR", Section = "Grill's Bar Section", Area = null, Capacity = 6 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILLSEA 1", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILLSEA 2", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILLSEA 3", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILL CANO 1", Section = "Grill's Bar Section", Area = null, Capacity = 4 });
        t.Add(new RestaurantTable { Id = id++, Name = "GRILL CANO 2", Section = "Grill's Bar Section", Area = null, Capacity = 4 });

        // ══════ SECTION: Other Tables ══════
        t.Add(new RestaurantTable { Id = id++, Name = "Boss", Section = "Other Tables", Area = null, Capacity = 10 });
        t.Add(new RestaurantTable { Id = id++, Name = "Staff", Section = "Other Tables", Area = null, Capacity = 4 });

        modelBuilder.Entity<RestaurantTable>().HasData(t);
    }
}
