using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.DTOs;

// Auth
public record LoginRequest(string Pin);
public record LoginResponse(int UserId, string FullName, UserRole Role, string Token, DateTime ExpiresAt);
public record UserDto(int Id, string FullName, UserRole Role, bool IsActive);
public record CreateUserRequest(string FullName, string Pin, UserRole Role);
public record UpdateUserRequest(string FullName, UserRole Role, bool IsActive);
public record AdminChangePinRequest(string NewPin);
public record CheckPinRequest(string Pin);

// Menu
public record CategoryDto(int Id, string Name, int SortOrder, bool IsActive);
public record CreateCategoryRequest(string Name, int SortOrder);
public record UpdateCategoryRequest(string Name, int SortOrder, bool IsActive);
public record MenuItemDto(int Id, string Name, decimal Price, string? Description, string? ImageUrl, int CategoryId, string CategoryName, bool IsAvailable, bool Is86, int SortOrder);
public record CreateMenuItemRequest(string Name, decimal Price, string? Description, string? ImageUrl, int CategoryId, bool IsAvailable);
public record UpdateMenuItemRequest(string Name, decimal Price, string? Description, string? ImageUrl, bool IsAvailable);
public record Toggle86Request(bool Is86);

// Table
public record TableDto(int Id, string Name, int Capacity, int GuestCount, TableStatus Status, string Section, string? Area, DateTime? OccupiedAt, decimal RunningBillTotal);
public record CreateTableRequest(string Name, int Capacity, string Section, string? Area);
public record UpdateTableRequest(string Name, int Capacity, string Section, string? Area);
public record TransferTableRequest(int ToTableId, int? OrderId, string? Reason);

// Order
public record OrderDto(int Id, string OrderNumber, OrderStatus Status, OrderType OrderType, int? TableId, string? TableName, int CreatedByUserId, string CreatedByName, int GuestCount, decimal SubTotal, decimal TaxAmount, decimal DiscountAmount, decimal TotalAmount, string? SpecialInstructions, DateTime CreatedAt, DateTime? ConfirmedAt, DateTime? CompletedAt, List<OrderItemDto> Items);
public record OrderItemDto(int Id, int MenuItemId, string MenuItemName, int Quantity, decimal UnitPrice, decimal TotalPrice, OrderItemStatus Status, string? SpecialInstructions, string? CancellationReason, List<OrderModifierDto> Modifiers);
public record OrderModifierDto(int Id, int ModifierOptionId, string OptionName, decimal AdditionalPrice);
public record CreateOrderRequest(int? TableId, OrderType OrderType, int GuestCount, string? SpecialInstructions, List<CreateOrderItemRequest> Items);
public record CreateOrderItemRequest(int MenuItemId, int Quantity, string? SpecialInstructions, List<int>? ModifierOptionIds);
public record UpdateOrderItemStatusRequest(OrderItemStatus Status);
public record RemoveOrderItemRequest(string Reason);
public record UpdateOrderStatusRequest(OrderStatus Status, string? Notes);
public record CreateOrderResponse(int Id, string OrderNumber, decimal TotalAmount);

// Kitchen
public record KitchenTicketDto(int Id, int OrderId, string OrderNumber, KitchenStation Station, KitchenTicketStatus Status, DateTime CreatedAt, DateTime? StartedAt, DateTime? CompletedAt, int Priority, bool IsFlagged, string? FlagColor, List<KitchenTicketItemDto> Items);
public record KitchenTicketItemDto(int Id, int OrderItemId, string MenuItemName, int Quantity, KitchenTicketItemStatus Status, string? SpecialInstructions);
public record UpdateKitchenTicketStatusRequest(KitchenTicketStatus Status);

// Payment
public record PaymentDto(int Id, int OrderId, string OrderNumber, string? ProcessedByName, PaymentMethod Method, PaymentStatus Status, decimal Amount, decimal TipAmount, decimal ChangeAmount, string? ReferenceNumber, DateTime CreatedAt, DateTime? CompletedAt);
public record ProcessPaymentRequest(int OrderId, PaymentMethod Method, decimal Amount, decimal TipAmount, string? ReferenceNumber);
public record ReceiptDto(int Id, string ReceiptNumber, bool IsPrinted, bool IsEmailed, string? EmailAddress, DateTime GeneratedAt);

// Dashboard
public record DashboardSummaryDto(int TotalTables, int AvailableTables, int OccupiedTables, int PendingOrders, int PreparingOrders, int ReadyOrders, decimal TodaySales, int TodayOrders);
public record TableMapDto(string MapPage, List<TableZoneGroupDto> Zones);
public record TableZoneGroupDto(string Zone, List<TableDto> Tables);

// Audit
public record AuditLogDto(int Id, string? UserName, AuditAction Action, string? Description, string? EntityType, int? EntityId, DateTime Timestamp);
