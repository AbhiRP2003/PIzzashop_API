using System.ComponentModel.DataAnnotations.Schema;
using Domain.BaseEntities;

namespace Domain.Entities;

[Table("users")]
public partial class User : SoftDeletableEntity<Guid>
{
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;
    
    public string? ResetPasswordToken { get; set; }
    
    public DateTime? ResetPasswordTokenExpiry { get; set; }
    
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? ProfileImage { get; set; }

    public string Phone { get; set; } = null!;

    public bool? IsActive { get; set; }


    public Guid CountryId { get; set; }
    public virtual Country? Country { get; set; }

    public Guid StateId { get; set; }
    public virtual State? State { get; set; }

    public Guid CityId { get; set; }
    public virtual City? City { get; set; }


    public string? Address { get; set; }

    public string? ZipCode { get; set; }


    public Guid RoleId { get; set; }
    public virtual UserRole? Role { get; set; }

    // public virtual ICollection<Category> CategoryCreatedByNavigations { get; set; } = new List<Category>();

    // public virtual ICollection<CategoryItem> CategoryItemCreatedByNavigations { get; set; } = new List<CategoryItem>();

    // public virtual ICollection<CategoryItem> CategoryItemUpdatedByNavigations { get; set; } = new List<CategoryItem>();

    // public virtual ICollection<Category> CategoryUpdatedByNavigations { get; set; } = new List<Category>();

    // public virtual ICollection<City> CityCreatedByNavigations { get; set; } = new List<City>();

    // public virtual ICollection<City> CityUpdatedByNavigations { get; set; } = new List<City>();

    // public virtual ICollection<Country> CountryCreatedByNavigations { get; set; } = new List<Country>();

    // public virtual ICollection<Country> CountryUpdatedByNavigations { get; set; } = new List<Country>();

    // public virtual ICollection<Customer> CustomerCreatedByNavigations { get; set; } = new List<Customer>();

    // public virtual ICollection<Customer> CustomerUpdatedByNavigations { get; set; } = new List<Customer>();

    // public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    // public virtual ICollection<ItemType> ItemTypeCreatedByNavigations { get; set; } = new List<ItemType>();

    // public virtual ICollection<ItemType> ItemTypeUpdatedByNavigations { get; set; } = new List<ItemType>();

    // public virtual ICollection<ItemsWithModifier> ItemsWithModifierCreatedByNavigations { get; set; } = new List<ItemsWithModifier>();

    // public virtual ICollection<ItemsWithModifier> ItemsWithModifierUpdatedByNavigations { get; set; } = new List<ItemsWithModifier>();

    // public virtual ICollection<Kot> KotCreatedByNavigations { get; set; } = new List<Kot>();

    // public virtual ICollection<Kot> KotUpdatedByNavigations { get; set; } = new List<Kot>();

    // public virtual ICollection<Modifier> ModifierCreatedByNavigations { get; set; } = new List<Modifier>();

    // public virtual ICollection<ModifierItem> ModifierItemCreatedByNavigations { get; set; } = new List<ModifierItem>();

    // public virtual ICollection<ModifierItem> ModifierItemUpdatedByNavigations { get; set; } = new List<ModifierItem>();

    // public virtual ICollection<Modifier> ModifierUpdatedByNavigations { get; set; } = new List<Modifier>();

    // public virtual ICollection<ModifiersGroup> ModifiersGroupCreatedByNavigations { get; set; } = new List<ModifiersGroup>();

    // public virtual ICollection<ModifiersGroup> ModifiersGroupUpdatedByNavigations { get; set; } = new List<ModifiersGroup>();

    // public virtual ICollection<OrderDetail> OrderDetailCreatedByNavigations { get; set; } = new List<OrderDetail>();

    // public virtual ICollection<OrderDetail> OrderDetailUpdatedByNavigations { get; set; } = new List<OrderDetail>();

    // public virtual ICollection<OrderItem> OrderItemCreatedByNavigations { get; set; } = new List<OrderItem>();

    // public virtual ICollection<OrderItem> OrderItemUpdatedByNavigations { get; set; } = new List<OrderItem>();

    // public virtual ICollection<OrderItemsModifier> OrderItemsModifierCreatedByNavigations { get; set; } = new List<OrderItemsModifier>();

    // public virtual ICollection<OrderItemsModifier> OrderItemsModifierUpdatedByNavigations { get; set; } = new List<OrderItemsModifier>();

    // public virtual ICollection<OrderTable> OrderTableCreatedByNavigations { get; set; } = new List<OrderTable>();

    // public virtual ICollection<OrderTable> OrderTableUpdatedByNavigations { get; set; } = new List<OrderTable>();

    // public virtual ICollection<OrderTaxMapping> OrderTaxMappingCreatedByNavigations { get; set; } = new List<OrderTaxMapping>();

    // public virtual ICollection<OrderTaxMapping> OrderTaxMappingUpdatedByNavigations { get; set; } = new List<OrderTaxMapping>();

    // public virtual ICollection<Permission> PermissionCreatedByNavigations { get; set; } = new List<Permission>();

    // public virtual ICollection<Permission> PermissionUpdatedByNavigations { get; set; } = new List<Permission>();


    // public virtual ICollection<RolePermission> RolePermissionCreatedByNavigations { get; set; } = new List<RolePermission>();

    // public virtual ICollection<RolePermission> RolePermissionUpdatedByNavigations { get; set; } = new List<RolePermission>();

    // public virtual ICollection<Section> SectionCreatedByNavigations { get; set; } = new List<Section>();

    // public virtual ICollection<Section> SectionUpdatedByNavigations { get; set; } = new List<Section>();

    // public virtual ICollection<State> StateCreatedByNavigations { get; set; } = new List<State>();

    // public virtual ICollection<State> StateUpdatedByNavigations { get; set; } = new List<State>();

    // public virtual ICollection<Table> TableCreatedByNavigations { get; set; } = new List<Table>();

    // public virtual ICollection<Table> TableUpdatedByNavigations { get; set; } = new List<Table>();

    // public virtual ICollection<Taxis> TaxisCreatedByNavigations { get; set; } = new List<Taxis>();

    // public virtual ICollection<Taxis> TaxisUpdatedByNavigations { get; set; } = new List<Taxis>();

    // public virtual ICollection<Unit> UnitCreatedByNavigations { get; set; } = new List<Unit>();

    // public virtual ICollection<Unit> UnitUpdatedByNavigations { get; set; } = new List<Unit>();

    // public virtual ICollection<UserProfile> UserProfileCreatedByNavigations { get; set; } = new List<UserProfile>();

    // public virtual ICollection<UserProfile> UserProfileUpdatedByNavigations { get; set; } = new List<UserProfile>();

    // public virtual ICollection<UserProfile> UserProfileUsers { get; set; } = new List<UserProfile>();

    // public virtual ICollection<WaitingList> WaitingListCreatedByNavigations { get; set; } = new List<WaitingList>();

    // public virtual ICollection<WaitingList> WaitingListUpdatedByNavigations { get; set; } = new List<WaitingList>();
}
