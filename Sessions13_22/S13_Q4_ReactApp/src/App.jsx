import { useEffect, useState } from 'react'

// Change to http://localhost:8080/api when using the IIS site
const API = 'http://localhost:5000/api'

export default function App() {
  const [items, setItems] = useState([])
  const [orders, setOrders] = useState([])
  const [name, setName] = useState('')
  const [price, setPrice] = useState('')
  const [customer, setCustomer] = useState('')
  const [error, setError] = useState('')

  async function load() {
    setItems(await (await fetch(API + '/fooditems')).json())
    setOrders(await (await fetch(API + '/orders')).json())
  }

  useEffect(() => {
    load().catch(() => setError('Cannot reach the API. Is it running?'))
  }, [])

  async function send(path, method, body) {
    try {
      const res = await fetch(API + path, {
        method,
        headers: { 'Content-Type': 'application/json' },
        body: body && JSON.stringify(body),
      })
      setError(res.ok ? '' : 'Request failed. Check the values you entered.')
      await load()
    } catch {
      setError('Cannot reach the API. Is it running?')
    }
  }

  return (
    <>
      <h1>Food ordering</h1>
      <p className="error">{error}</p>

      <h2>Add food item</h2>
      <input placeholder="Name" value={name} onChange={e => setName(e.target.value)} />
      <input placeholder="Price" type="number" value={price} onChange={e => setPrice(e.target.value)} />
      <button onClick={() => send('/fooditems', 'POST', { name, price: Number(price) })}>Add item</button>

      <h2>Menu</h2>
      <input placeholder="Your name" value={customer} onChange={e => setCustomer(e.target.value)} />
      <ul>
        {items.map(i => (
          <li key={i.id}>
            {i.name}, Rs.{i.price}{' '}
            <button onClick={() => send('/orders', 'POST', { customerName: customer, foodItemId: i.id, quantity: 1 })}>Order</button>
            <button onClick={() => send('/fooditems/' + i.id, 'DELETE')}>Delete item</button>
          </li>
        ))}
      </ul>

      <h2>Orders</h2>
      <ul>
        {orders.map(o => (
          <li key={o.id}>
            {o.customerName}: {o.foodItem?.name} x {o.quantity}{' '}
            <button onClick={() => send('/orders/' + o.id, 'DELETE')}>Cancel order</button>
          </li>
        ))}
      </ul>
    </>
  )
}
