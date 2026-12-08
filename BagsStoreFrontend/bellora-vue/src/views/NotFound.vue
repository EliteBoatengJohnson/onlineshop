<script setup>
import ProductCard from '../components/ProductCard.vue'
import { products } from '../data/products'
</script>
<template>
  <div class="mx-auto max-w-7xl px-4 py-16 text-center md:px-8">
    <p class="font-display text-8xl font-semibold text-secondary/30">404</p>
    <h1 class="mt-2 font-headline text-4xl font-semibold">This Bag Has Left the Runway.</h1>
    <p class="mx-auto mt-3 max-w-md text-sm text-on-surface-variant">The page or bag you're looking for may have sold out or moved. Let's get you back to the collection.</p>
    <div class="mt-6 flex justify-center gap-3"><router-link to="/shop" class="btn-primary">Explore All Bags →</router-link><router-link to="/track" class="btn-outline">Track an Order</router-link></div>
    <h2 class="mb-6 mt-16 text-left font-headline text-2xl font-semibold">Popular Picks Right Now</h2>
    <div class="grid grid-cols-2 gap-5 text-left lg:grid-cols-4"><ProductCard v-for="p in products.slice(1, 5)" :key="p.id" :p="p" /></div>
  </div>
</template>
