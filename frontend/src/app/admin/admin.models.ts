export interface InventoryItem {inventoryId:number;productId:number;productName:string;availableStock:number;reorderLevel:number;lastUpdated:string;isActive:boolean;}
export interface DashboardSummary {totalSales:number;totalOrders:number;totalProducts:number;totalCustomers:number;orderStatuses:{status:string;count:number}[];productSales:{productId:number;productName:string;quantity:number;sales:number}[];lowStockCount:number;outOfStockCount:number;}
export type StockFilter='all'|'low'|'out';
