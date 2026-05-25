export interface Product {
  id: number;
  name: string;
  description: string;
  categoryId: number;
  categoryName: string;
  price: number;
  brightness: number;
  wattage: number;
  colorTemperature: string;
  imageUrl: string;
  stock: number;
  isActive: boolean;
}

export interface ProductListItem {
  id: number;
  name: string;
  categoryName: string;
  price: number;
  brightness: number;
  imageUrl: string;
  inStock: boolean;
}

export interface ProductFilter {
  searchTerm?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  minBrightness?: number;
  maxBrightness?: number;
  page?: number;
  pageSize?: number;
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
