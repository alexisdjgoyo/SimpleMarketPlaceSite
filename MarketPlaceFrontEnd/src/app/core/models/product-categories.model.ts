export class ProductCategories {
  static readonly Electronics = 'Electronics';
  static readonly Clothing = 'Clothing';
  static readonly Home = 'Home';
  static readonly Sports = 'Sports';
  static readonly Books = 'Books';
  static readonly Toys = 'Toys';
  static readonly Automotive = 'Automotive';
  static readonly Other = 'Other';

  static getAll(): string[] {
    return [
      this.Electronics,
      this.Clothing,
      this.Home,
      this.Sports,
      this.Books,
      this.Toys,
      this.Automotive,
      this.Other
    ];
  }
}

