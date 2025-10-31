export interface CreateListingRequest {
  title: string;
  description: string;
  price: number;
  category: string;
  condition: string;
  location?: string;
  listingType: 'Sale' | 'Auction';
  images: CreateListingImageRequest[];
}

export interface CreateListingImageRequest {
  imageUrl: string;
  isPrimary: boolean;
  displayOrder: number;
}

export interface UpdateListingRequest {
  title: string;
  description: string;
  price: number;
  category: string;
  condition: string;
  location?: string;
}

