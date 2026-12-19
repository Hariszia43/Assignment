export interface Product {
  id: string;
  name: string;
  colour: string;
  price: number;
}

export interface NewProduct {
  name: string;
  colour: string;
  price: number;
}

// The API key is read from web/.env.local (VITE_API_KEY). Defaults to the API's development key.
const headers = {
  'Content-Type': 'application/json',
  'X-Api-Key': import.meta.env.VITE_API_KEY ?? 'dev-api-key',
};

export async function getProducts(colour: string): Promise<Product[]> {
  const query = colour ? `?colour=${encodeURIComponent(colour)}` : '';
  const response = await fetch(`/api/products${query}`, { headers });
  if (!response.ok) throw new Error(`Failed to load products (${response.status})`);
  return response.json();
}

export async function createProduct(product: NewProduct): Promise<Product> {
  const response = await fetch('/api/products', { method: 'POST', headers, body: JSON.stringify(product) });
  if (!response.ok) throw new Error(`Failed to create product (${response.status})`);
  return response.json();
}
