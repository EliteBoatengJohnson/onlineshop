import { createRouter, createWebHistory } from 'vue-router'
const r = (path, name, file) => ({ path, name, component: () => import(`./views/${file}.vue`) })
export default createRouter({
  history: createWebHistory(),
  routes: [
    r('/', 'home', 'Home'), r('/shop', 'shop', 'Shop'), r('/product/:id', 'product', 'Product'),
    r('/cart', 'cart', 'Cart'), r('/checkout', 'checkout', 'Checkout'),
    r('/order-confirmed/:id', 'confirmed', 'OrderConfirmed'), r('/track', 'track', 'Track'),
    r('/wishlist', 'wishlist', 'Wishlist'), r('/review/:id?', 'review', 'WriteReview'),
    r('/:pathMatch(.*)*', 'notfound', 'NotFound')
  ],
  scrollBehavior: () => ({ top: 0, behavior: 'smooth' })
})
