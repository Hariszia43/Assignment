import { useEffect, useState, type FormEvent } from 'react';
import { createProduct, getProducts, type Product } from './api';

export function App() {
  const [products, setProducts] = useState<Product[]>([]);
  const [colourFilter, setColourFilter] = useState('');
  const [error, setError] = useState('');

  const [name, setName] = useState('');
  const [colour, setColour] = useState('');
  const [price, setPrice] = useState('');

  async function loadProducts() {
    try {
      setError('');
      setProducts(await getProducts(colourFilter.trim()));
    } catch (e) {
      setError((e as Error).message);
    }
  }

  // Reload the list whenever the colour filter changes.
  useEffect(() => {
    loadProducts();
  }, [colourFilter]);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    try {
      setError('');
      await createProduct({ name, colour, price: Number(price) });
      setName('');
      setColour('');
      setPrice('');
      await loadProducts();
    } catch (e) {
      setError((e as Error).message);
    }
  }

  return (
    <main>
      <h1>Products</h1>

      <form onSubmit={handleSubmit}>
        <h2>Add product</h2>
        <input placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} required />
        <input placeholder="Colour" value={colour} onChange={(e) => setColour(e.target.value)} required />
        <input placeholder="Price" type="number" step="0.01" min="0.01" value={price} onChange={(e) => setPrice(e.target.value)} required />
        <button type="submit">Add</button>
      </form>

      <h2>Product list</h2>
      <input placeholder="Filter by colour" value={colourFilter} onChange={(e) => setColourFilter(e.target.value)} />

      {error && <p className="error">{error}</p>}

      <table>
        <thead>
          <tr>
            <th>Name</th>
            <th>Colour</th>
            <th>Price</th>
          </tr>
        </thead>
        <tbody>
          {products.map((p) => (
            <tr key={p.id}>
              <td>{p.name}</td>
              <td>{p.colour}</td>
              <td>{p.price.toFixed(2)}</td>
            </tr>
          ))}
        </tbody>
      </table>
      {products.length === 0 && <p>No products found.</p>}
    </main>
  );
}
