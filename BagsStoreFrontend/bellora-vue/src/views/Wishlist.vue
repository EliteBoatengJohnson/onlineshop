<script setup>
import { computed } from 'vue'
import { state, byId, money, addToCart, toggleWish } from '../store'
const items = computed(() => state.wishlist.map(byId).filter(Boolean))
const move = p => { addToCart(p.id); toggleWish(p.id) }
</script>
<template>
  <div class="mx-auto max-w-5xl px-4 py-12 md:px-8">
    <h1 class="font-headline text-4xl font-semibold">Your Saved Bags <span class="text-lg font-body font-normal text-on-surface-variant">({{ items.length }} items)</span></h1>
    <p class="mt-2 text-sm text-on-surface-variant">Saved automatically on this browser — no account needed.</p>
    <div v-if="!items.length" class="mt-10 rounded-lg bg-surface-container-low py-24 text-center"><span class="icon icon-fill text-5xl text-secondary">favorite</span><p class="mt-3 font-headline text-2xl">Your wishlist is empty</p><p class="mt-1 text-sm text-on-surface-variant">Tap the heart icon on any bag to save it here.</p><router-link to="/shop" class="btn-primary mt-6">Explore Bags</router-link></div>
    <transition-group v-else name="page" tag="div" class="mt-8 divide-y divide-outline-variant border-y border-outline-variant">
      <div v-for="p in items" :key="p.id" class="flex items-center gap-4 py-5">
        <router-link :to="`/product/${p.id}`" class="h-24 w-24 shrink-0 overflow-hidden rounded-md bg-surface-container"><img :src="p.images[0]" :alt="p.name" class="h-full w-full object-cover" /></router-link>
        <div class="flex-1"><router-link :to="`/product/${p.id}`" class="font-headline text-lg font-semibold hover:text-secondary">{{ p.name }}</router-link><p class="text-xs text-on-surface-variant">Color: {{ p.color }}</p><p class="mt-1 font-semibold tabular-nums">{{ money(p.price) }}</p><p class="text-xs font-semibold" :class="p.stock ? 'text-success' : 'text-error'">{{ p.stock ? 'In Stock' : 'Out of Stock' }}</p></div>
        <button class="btn-primary !px-5 !py-2.5" :disabled="!p.stock" @click="move(p)">Move to Cart</button>
        <button aria-label="Remove" class="text-on-surface-variant hover:text-error" @click="toggleWish(p.id)"><span class="icon">close</span></button>
      </div>
    </transition-group>
  </div>
</template>
