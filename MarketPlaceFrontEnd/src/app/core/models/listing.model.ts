import { UserSummary } from './user.model';

export interface Listing {
  id: number;
  title: string;
  description: string;
  price: number;
  category: string;
  condition: string;
  location?: string;
  listingType: 'Sale' | 'Auction';
  status: string;
  viewCount: number;
  images: ListingImage[];
  user: UserSummary;
  createdAt: string;
  updatedAt: string;
}

export interface ListingImage {
  id: number;
  imageUrl: string;
  isPrimary: boolean;
  displayOrder: number;
}

export interface PaginatedResponse<T> {
  data: T[];
  pagination: PaginationInfo;
}

export interface PaginationInfo {
  currentPage: number;
  pageSize: number;
  totalPages: number;
  totalCount: number;
}

export interface ListingQueryParams {
  page?: number;
  pageSize?: number;
  category?: string;
  listingType?: 'Sale' | 'Auction';
  minPrice?: number;
  maxPrice?: number;
  search?: string;
  sortBy?: 'createdAt' | 'price' | 'views';
  sortOrder?: 'asc' | 'desc';
}

