export interface OrderLine {productId:number;name:string;quantity:number;unitPrice:number;subtotal:number;}
export interface Order {orderId:number;orderDate:string;totalAmount:number;orderStatus:string;deliveryAddress:string;paymentMethod:string;paymentStatus:string;items:OrderLine[];}
export interface CheckoutRequest {deliveryAddress:string;paymentMethod:string;simulateFailure:boolean;}
