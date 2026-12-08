# Bellora Ghana — Vue 3 storefront
npm install && npm run dev   (build: npm run build)

Vue 3 + Vite + Vue Router + Tailwind (design tokens from bellora_ghana_design_system.md).
Cart, wishlist and orders persist in localStorage (guest-first, no login).
Checkout simulates payment — swap `submit()` in src/views/Checkout.vue for a Paystack/Hubtel call + your API.
Home hero slideshow: src/components/HeroSlider.vue, slides in src/data/products.js.
Product images use the URLs from your Stitch exports; download them into /public/img for production.
