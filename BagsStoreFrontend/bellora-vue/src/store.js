import { reactive, computed, watch } from 'vue'
import { products } from './data/products'

const KEY = 'bellora-v1'
const saved = (() => { try { return JSON.parse(localStorage.getItem(KEY)) || {} } catch { return {} } })()
export const state = reactive({
  cart: saved.cart || [{ id: 'h9061', qty: 1 }, { id: 'z4022', qty: 1 }], // [{id, qty}]
  wishlist: saved.wishlist || ['h9061', 'z4022', 'e5501', 'k1190'],
  promo: saved.promo || '',
  orders: saved.orders || [],
  toast: ''
})
watch(state, () => { try { localStorage.setItem(KEY, JSON.stringify({ cart: state.cart, wishlist: state.wishlist, promo: state.promo, orders: state.orders })) } catch {} }, { deep: true })

export const money = n => `GHS ${Number(n).toFixed(2)}`
export const byId = id => products.find(p => p.id === id)
let t
export const notify = msg => { state.toast = msg; clearTimeout(t); t = setTimeout(() => (state.toast = ''), 2200) }

export const cartLines = computed(() => state.cart.map(l => ({ ...l, p: byId(l.id) })).filter(l => l.p))
export const cartCount = computed(() => state.cart.reduce((n, l) => n + l.qty, 0))
export const subtotal = computed(() => cartLines.value.reduce((n, l) => n + l.p.price * l.qty, 0))
export const discount = computed(() => (state.promo === 'WELCOME10' ? Math.round(subtotal.value * 0.1 * 100) / 100 : 0))

export function addToCart(id, qty = 1) {
  const p = byId(id); if (!p || p.stock < 1) return
  const l = state.cart.find(x => x.id === id)
  if (l) l.qty = Math.min(p.stock, l.qty + qty); else state.cart.push({ id, qty: Math.min(p.stock, qty) })
  notify(`${p.name} added to cart`)
}
export const setQty = (id, q) => { const l = state.cart.find(x => x.id === id); if (l) l.qty = Math.max(1, Math.min(byId(id).stock, q)) }
export const removeFromCart = id => { state.cart = state.cart.filter(l => l.id !== id) }
export const toggleWish = id => {
  const i = state.wishlist.indexOf(id)
  if (i > -1) { state.wishlist.splice(i, 1); notify('Removed from saved bags') } else { state.wishlist.push(id); notify('Saved to your bags') }
}
export const isWished = id => state.wishlist.includes(id)
export const applyPromo = code => { if (code.trim().toUpperCase() === 'WELCOME10') { state.promo = 'WELCOME10'; return true } return false }
export const deliveryFee = region => (region === 'Greater Accra (Accra / Tema)' ? 25 : 45)
