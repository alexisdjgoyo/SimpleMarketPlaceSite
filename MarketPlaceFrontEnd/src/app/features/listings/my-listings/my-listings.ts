import { Component, ChangeDetectionStrategy, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { NavbarComponent } from '../../../shared/components/navbar/navbar';
import { ListingService } from '../../../core/services/listing.service';
import { Listing, PaginatedResponse } from '../../../core/models/listing.model';

@Component({
  selector: 'app-my-listings',
  imports: [CommonModule, RouterModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './my-listings.html',
  styleUrl: './my-listings.css'
})
export class MyListingsComponent implements OnInit {
  private listingService = inject(ListingService);

  listings = signal<Listing[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  selectedStatus = signal<string>('');

  statusOptions = [
    { value: '', label: 'Todos' },
    { value: 'Active', label: 'Activos' },
    { value: 'Sold', label: 'Vendidos' },
    { value: 'Expired', label: 'Expirados' }
  ];

  ngOnInit(): void {
    this.loadListings();
  }

  loadListings(): void {
    this.loading.set(true);
    this.error.set(null);

    const status = this.selectedStatus() || undefined;

    this.listingService.getMyListings(status).subscribe({
      next: (response: PaginatedResponse<Listing>) => {
        this.listings.set(response.data);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cargar tus anuncios');
        this.loading.set(false);
      }
    });
  }

  onStatusChange(status: string): void {
    this.selectedStatus.set(status);
    this.loadListings();
  }

  onDelete(listingId: number, event: Event): void {
    event.stopPropagation();
    
    if (!confirm('¿Estás seguro de que quieres eliminar este anuncio?')) {
      return;
    }

    this.listingService.deleteListing(listingId).subscribe({
      next: () => {
        // Remover el listing de la lista
        this.listings.update(listings => listings.filter(l => l.id !== listingId));
      },
      error: (err) => {
        alert(err.error?.message || 'Error al eliminar el anuncio');
      }
    });
  }

  formatPrice(price: number): string {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'EUR'
    }).format(price);
  }

  getPrimaryImage(listing: Listing): string {
    const primaryImage = listing.images.find(img => img.isPrimary);
    return primaryImage?.imageUrl || listing.images[0]?.imageUrl || 'https://dummyimage.com/400x300/fff/aaa&text=No+Image';
  }

  getStatusBadgeClass(status: string): string {
    switch (status) {
      case 'Active':
        return 'badge-active';
      case 'Sold':
        return 'badge-sold';
      case 'Expired':
        return 'badge-expired';
      default:
        return 'badge-default';
    }
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'Active':
        return 'Activo';
      case 'Sold':
        return 'Vendido';
      case 'Expired':
        return 'Expirado';
      default:
        return status;
    }
  }

  getSelectedStatusLabel(): string {
    const status = this.selectedStatus();
    const option = this.statusOptions.find(o => o.value === status);
    return option?.label || 'Todos';
  }
}

