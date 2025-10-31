import { Component, ChangeDetectionStrategy, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { NavbarComponent } from '../../../shared/components/navbar/navbar';
import { ListingService } from '../../../core/services/listing.service';
import { UpdateListingRequest } from '../../../core/models/create-listing.model';
import { ProductCategories } from '../../../core/models/product-categories.model';

@Component({
  selector: 'app-edit-listing',
  imports: [CommonModule, ReactiveFormsModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './edit-listing.html',
  styleUrl: './edit-listing.css'
})
export class EditListingComponent implements OnInit {
  private listingService = inject(ListingService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private fb = inject(FormBuilder);

  listingForm: FormGroup;
  loading = signal<boolean>(false);
  loadingListing = signal<boolean>(true);
  error = signal<string | null>(null);
  listingId = signal<number | null>(null);

  categories = ProductCategories.getAll();
  conditions = ['New', 'Used', 'Refurbished'];

  constructor() {
    this.listingForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.required, Validators.maxLength(2000)]],
      price: [0, [Validators.required, Validators.min(0.01), Validators.max(999999.99)]],
      category: ['', [Validators.required]],
      condition: ['', [Validators.required]],
      location: ['', [Validators.maxLength(200)]]
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.listingId.set(parseInt(id, 10));
      this.loadListing(parseInt(id, 10));
    } else {
      this.error.set('ID de anuncio no válido');
      this.loadingListing.set(false);
    }
  }

  loadListing(id: number): void {
    this.loadingListing.set(true);
    this.error.set(null);

    this.listingService.getListingById(id).subscribe({
      next: (listing) => {
        // Verificar que el usuario es el propietario
        // Esto debería verificarse en el backend también
        this.listingForm.patchValue({
          title: listing.title,
          description: listing.description,
          price: listing.price,
          category: listing.category,
          condition: listing.condition,
          location: listing.location || ''
        });
        this.loadingListing.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cargar el anuncio');
        this.loadingListing.set(false);
      }
    });
  }

  onSubmit(): void {
    if (this.listingForm.invalid) {
      this.markFormGroupTouched(this.listingForm);
      return;
    }

    const listingId = this.listingId();
    if (!listingId) {
      this.error.set('ID de anuncio no válido');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const request: UpdateListingRequest = {
      title: this.listingForm.value.title,
      description: this.listingForm.value.description,
      price: parseFloat(this.listingForm.value.price),
      category: this.listingForm.value.category,
      condition: this.listingForm.value.condition,
      location: this.listingForm.value.location || undefined
    };

    this.listingService.updateListing(listingId, request).subscribe({
      next: (listing) => {
        this.router.navigate(['/listings', listing.id]);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al actualizar el anuncio');
        this.loading.set(false);
      }
    });
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
      if (control instanceof FormGroup) {
        this.markFormGroupTouched(control);
      }
    });
  }

  goBack(): void {
    const listingId = this.listingId();
    if (listingId) {
      this.router.navigate(['/listings', listingId]);
    } else {
      this.router.navigate(['/dashboard']);
    }
  }

  onDelete(): void {
    const listingId = this.listingId();
    if (!listingId) return;

    if (!confirm('¿Estás seguro de que quieres eliminar este anuncio? Esta acción no se puede deshacer.')) {
      return;
    }

    this.listingService.deleteListing(listingId).subscribe({
      next: () => {
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al eliminar el anuncio');
      }
    });
  }
}

