export interface Category {
  id: number;
  name: string;
  description: string;
  imageUrl: string;
  displayOrder: number;
  productCount: number;
}

export interface CategoryListItem {
  id: number;
  name: string;
  imageUrl: string;
  productCount: number;
}
