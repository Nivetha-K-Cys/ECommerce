export const API = 'http://localhost:5050/api';
export function errorMessage(e: any): string { return e?.error?.errors ? Object.values(e.error.errors).flat().join(' ') : e?.error?.title || 'Request failed. Check the API connection.'; }
