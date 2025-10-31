import { Component, ChangeDetectionStrategy, signal, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NavbarComponent } from '../../shared/components/navbar/navbar';
import { ListingService } from '../../core/services/listing.service';
import { Listing, ListingQueryParams, PaginatedResponse } from '../../core/models/listing.model';
import { ProductCategories } from '../../core/models/product-categories.model';

@Component({
  selector: 'app-marketplace',
  imports: [CommonModule, RouterModule, FormsModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './marketplace.html',
  styleUrl: './marketplace.css'
})
export class MarketplaceComponent {
  private listingService = inject(ListingService);
  
  listings = signal<Listing[]>([]);
  pagination = signal({ currentPage: 1, pageSize: 12, totalPages: 0, totalCount: 0 });
  loading = signal<boolean>(false);
  
  // Filters
  selectedCategory = signal<string>('');
  selectedListingType = signal<string>('');
  searchTerm = signal<string>('');
  sortBy = signal<'createdAt' | 'price' | 'views'>('createdAt');
  sortOrder = signal<'asc' | 'desc'>('desc');
  
  categories = ['', ...ProductCategories.getAll()];
  listingTypes = ['', 'Sale', 'Auction'];
  sortOptions = [
    { value: 'createdAt', label: 'Fecha' },
    { value: 'price', label: 'Precio' },
    { value: 'views', label: 'Vistas' }
  ];
  
  hasListings = computed(() => this.listings().length > 0);
  hasMorePages = computed(() => this.pagination().currentPage < this.pagination().totalPages);
  hasPreviousPage = computed(() => this.pagination().currentPage > 1);

  constructor() {
    this.loadListings();
  }

  loadListings(): void {
    this.loading.set(true);
    
    const params: ListingQueryParams = {
      page: this.pagination().currentPage,
      pageSize: this.pagination().pageSize,
      category: this.selectedCategory() || undefined,
      listingType: this.selectedListingType() as 'Sale' | 'Auction' || undefined,
      search: this.searchTerm() || undefined,
      sortBy: this.sortBy(),
      sortOrder: this.sortOrder()
    };

    this.listingService.getListings(params).subscribe({
      next: (response: PaginatedResponse<Listing>) => {
        this.listings.set(response.data);
        this.pagination.set(response.pagination);
        this.loading.set(false);
      },
      error: (error) => {
        console.error('Error loading listings:', error);
        this.loading.set(false);
      }
    });
  }

  onCategoryChange(category: string): void {
    this.selectedCategory.set(category);
    this.pagination.update(p => ({ ...p, currentPage: 1 }));
    this.loadListings();
  }

  onListingTypeChange(listingType: string): void {
    this.selectedListingType.set(listingType);
    this.pagination.update(p => ({ ...p, currentPage: 1 }));
    this.loadListings();
  }

  onSearch(): void {
    this.pagination.update(p => ({ ...p, currentPage: 1 }));
    this.loadListings();
  }

  onSortChange(sortBy: 'createdAt' | 'price' | 'views', sortOrder: 'asc' | 'desc'): void {
    this.sortBy.set(sortBy);
    this.sortOrder.set(sortOrder);
    this.loadListings();
  }

  goToPage(page: number): void {
    this.pagination.update(p => ({ ...p, currentPage: page }));
    this.loadListings();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  getPrimaryImage(listing: Listing): string {
    const primaryImage = listing.images.find(img => img.isPrimary);
    return primaryImage?.imageUrl || listing.images[0]?.imageUrl || 'https://dummyimage.com/600x400/fff/aaa&text=No+Image';
  }

  formatPrice(price: number): string {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'EUR'
    }).format(price);
  }

  getCategoryLabel(category: string): string {
    if (!category) return 'Todas';
    return category;
  }
}

