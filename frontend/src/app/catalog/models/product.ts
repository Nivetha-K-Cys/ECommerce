export interface ProductInput { name: string; description: string; price: number; stock: number; categoryId: number; isActive: boolean; }
export interface CatalogProduct extends ProductInput { id: number; category: string; }
