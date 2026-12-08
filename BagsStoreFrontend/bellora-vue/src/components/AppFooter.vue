<template>
  <footer class="border-t border-outline-variant bg-surface-container-low">
    <div class="mx-auto grid max-w-7xl gap-10 px-4 py-14 md:grid-cols-4 md:px-8">
      <div class="md:col-span-2">
        <div class="font-headline text-2xl font-semibold">Bellora <span class="text-sm uppercase tracking-widest text-on-surface-variant">Ghana</span></div>
        <p class="mt-3 max-w-sm text-sm text-on-surface-variant">Timeless handbags for modern women across Ghana. Guest-first shopping with Mobile Money &amp; nationwide delivery.</p>
      </div>
      <div><h4 class="label">Shop</h4>
        <router-link class="block py-1 text-sm hover:text-secondary" to="/shop">All Ladies' Bags</router-link>
        <router-link class="block py-1 text-sm hover:text-secondary" to="/shop?type=Tote">Tote Bags</router-link>
        <router-link class="block py-1 text-sm hover:text-secondary" to="/shop?type=Crossbody">Crossbody Bags</router-link>
      </div>
      <div id="footer-contact"><h4 class="label">Help</h4>
        <router-link class="block py-1 text-sm hover:text-secondary" to="/track">Track Your Order</router-link>
        <router-link class="block py-1 text-sm hover:text-secondary" to="/wishlist">Saved Bags</router-link>
        <router-link class="block py-1 text-sm hover:text-secondary" to="/review">Write a Review</router-link>
        <a class="block py-1 text-sm hover:text-secondary" href="https://wa.me/233240001234">WhatsApp +233 24 000 1234</a>
      </div>
    </div>
    <div class="border-t border-outline-variant py-5 text-center text-xs text-on-surface-variant">© 2026 Bellora Ghana. All rights reserved. • Guest-First Checkout • MTN MoMo, Telecel Cash, AT Money &amp; Cards</div>
  </footer>
</template>
