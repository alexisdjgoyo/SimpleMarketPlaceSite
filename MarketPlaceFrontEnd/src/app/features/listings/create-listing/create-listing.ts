import { Component, ChangeDetectionStrategy, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NavbarComponent } from '../../../shared/components/navbar/navbar';
import { ListingService } from '../../../core/services/listing.service';
import { CreateListingRequest, CreateListingImageRequest } from '../../../core/models/create-listing.model';
import { ProductCategories } from '../../../core/models/product-categories.model';

@Component({
  selector: 'app-create-listing',
  imports: [CommonModule, ReactiveFormsModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './create-listing.html',
  styleUrl: './create-listing.css'
})
export class CreateListingComponent {
  private listingService = inject(ListingService);
  private router = inject(Router);
  private fb = inject(FormBuilder);

  listingForm: FormGroup;
  images = signal<CreateListingImageRequest[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);

  categories = ProductCategories.getAll();
  conditions = ['New', 'Used', 'Refurbished'];
  listingTypes = ['Sale', 'Auction'];

  constructor() {
    this.listingForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.required, Validators.maxLength(2000)]],
      price: [0, [Validators.required, Validators.min(0.01), Validators.max(999999.99)]],
      category: ['', [Validators.required]],
      condition: ['', [Validators.required]],
      location: ['', [Validators.maxLength(200)]],
      listingType: ['Sale', [Validators.required]],
      imageUrl: [''] // Para agregar imágenes
    });

    // Agregar una imagen por defecto
    this.addImage();
  }

  addImage(): void {
    const currentImages = this.images();
    const newImage: CreateListingImageRequest = {
      imageUrl: '',
      isPrimary: currentImages.length === 0,
      displayOrder: currentImages.length
    };
    this.images.update(imgs => [...imgs, newImage]);
  }

  removeImage(index: number): void {
    this.images.update(imgs => {
      const newImages = imgs.filter((_, i) => i !== index);
      // Si removimos la imagen primaria, hacer que la primera sea primaria
      if (newImages.length > 0 && !newImages.some(img => img.isPrimary)) {
        newImages[0].isPrimary = true;
      }
      // Reordenar displayOrder
      return newImages.map((img, i) => ({ ...img, displayOrder: i }));
    });
  }

  setPrimaryImage(index: number): void {
    this.images.update(imgs => 
      imgs.map((img, i) => ({ ...img, isPrimary: i === index }))
    );
  }

  updateImageUrl(index: number, url: string): void {
    this.images.update(imgs => {
      const updated = [...imgs];
      updated[index] = { ...updated[index], imageUrl: url };
      return updated;
    });
  }

  onSubmit(): void {
    if (this.listingForm.invalid) {
      this.markFormGroupTouched(this.listingForm);
      return;
    }

    const images = this.images().filter(img => img.imageUrl.trim() !== '');
    if (images.length === 0) {
      this.error.set('Debes agregar al menos una imagen');
      return;
    }

    if (!images.some(img => img.isPrimary)) {
      this.error.set('Debes marcar una imagen como primaria');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const request: CreateListingRequest = {
      title: this.listingForm.value.title,
      description: this.listingForm.value.description,
      price: parseFloat(this.listingForm.value.price),
      category: this.listingForm.value.category,
      condition: this.listingForm.value.condition,
      location: this.listingForm.value.location || undefined,
      listingType: this.listingForm.value.listingType as 'Sale' | 'Auction',
      images: images
    };

    this.listingService.createListing(request).subscribe({
      next: (listing) => {
        this.router.navigate(['/listings', listing.id]);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al crear el anuncio');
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
    this.router.navigate(['/dashboard']);
  }

  getImagesCount(): number {
    return this.images().filter(img => img.imageUrl.trim() !== '').length;
  }
}

