import { Component, ChangeDetectionStrategy, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { NavbarComponent } from '../../../shared/components/navbar/navbar';
import { ListingService } from '../../../core/services/listing.service';
import { AuthService } from '../../../core/services/auth.service';
import { MessageService } from '../../../core/services/message.service';
import { Listing } from '../../../core/models/listing.model';

@Component({
  selector: 'app-listing-detail',
  imports: [CommonModule, RouterModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './listing-detail.html',
  styleUrl: './listing-detail.css'
})
export class ListingDetailComponent implements OnInit {
  private listingService = inject(ListingService);
  private authService = inject(AuthService);
  private messageService = inject(MessageService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  listing = signal<Listing | null>(null);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  selectedImageIndex = signal<number>(0);

  isAuthenticated = signal<boolean>(false);
  isOwner = signal<boolean>(false);

  ngOnInit(): void {
    this.isAuthenticated.set(this.authService.isAuthenticated());
    
    const listingId = this.route.snapshot.paramMap.get('id');
    if (listingId) {
      this.loadListing(parseInt(listingId, 10));
    }
  }

  loadListing(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.listingService.getListingById(id).subscribe({
      next: (listing) => {
        this.listing.set(listing);
        if (this.isAuthenticated()) {
          const currentUser = this.authService.getCurrentUser();
          if (currentUser) {
            this.isOwner.set(currentUser.id === listing.user.id);
          }
        }
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cargar el anuncio');
        this.loading.set(false);
      }
    });
  }

  selectImage(index: number): void {
    this.selectedImageIndex.set(index);
  }

  getPrimaryImage(): string {
    const listing = this.listing();
    if (!listing || listing.images.length === 0) {
      return 'https://dummyimage.com/800x600/fff/aaa&text=No+Image';
    }
    return listing.images[this.selectedImageIndex()]?.imageUrl || listing.images[0].imageUrl;
  }

  getAllImages(): string[] {
    const listing = this.listing();
    if (!listing) return [];
    return listing.images.map(img => img.imageUrl);
  }

  formatPrice(price: number): string {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'EUR'
    }).format(price);
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return new Intl.DateTimeFormat('es-ES', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    }).format(date);
  }

  onSendMessage(): void {
    if (!this.isAuthenticated()) {
      // Redirigir a login si no está autenticado
      this.router.navigate(['/auth/login'], {
        queryParams: { returnUrl: this.router.url }
      });
      return;
    }

    const listing = this.listing();
    if (!listing) return;

    // Crear conversación o navegar a la existente
    const message = prompt(`Envía un mensaje a ${listing.user.username} sobre "${listing.title}":`);
    
    if (message && message.trim()) {
      this.messageService.createConversation({
        listingId: listing.id,
        message: message.trim()
      }).subscribe({
        next: (conversation) => {
          this.router.navigate(['/messages', conversation.id]);
        },
        error: (err) => {
          alert(err.error?.message || 'Error al crear la conversación');
        }
      });
    }
  }

  goBack(): void {
    this.router.navigate(['/marketplace']);
  }
}

