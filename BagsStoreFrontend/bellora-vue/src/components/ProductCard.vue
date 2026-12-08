<script setup>
import { money, addToCart, toggleWish, isWished } from '../store'
defineProps({ p: Object })
</script>
<template>
  <article class="group flex flex-col">
    <div class="relative aspect-square overflow-hidden rounded-lg bg-surface-container">
      <router-link :to="`/product/${p.id}`"><img :src="p.images[0]" :alt="p.name" loading="lazy" class="h-full w-full object-cover transition-transform duration-700 group-hover:scale-105" /></router-link>
      <span v-if="p.stock === 0" class="absolute left-3 top-3 rounded-full bg-error px-3 py-1 text-[11px] font-semibold uppercase tracking-wider text-white">Sold Out</span>
      <span v-else-if="p.was" class="absolute left-3 top-3 rounded-full bg-primary px-3 py-1 text-[11px] font-semibold uppercase tracking-wider text-white">-{{ Math.round((1 - p.price / p.was) * 100) }}%</span>
      <span v-else-if="p.isNew" class="absolute left-3 top-3 rounded-full bg-surface px-3 py-1 text-[11px] font-semibold uppercase tracking-wider text-primary">New</span>
      <button :aria-label="isWished(p.id) ? 'Remove from saved' : 'Save bag'" class="absolute right-3 top-3 flex h-9 w-9 items-center justify-center rounded-full bg-surface/90 transition-transform hover:scale-110" @click="toggleWish(p.id)">
        <span class="icon text-[20px] text-primary" :class="{ 'icon-fill': isWished(p.id) }">favorite</span>
      </button>
    </div>
    <div class="mt-4 flex flex-1 flex-col gap-1">
      <span class="text-xs font-semibold uppercase tracking-wider text-on-surface-variant">{{ p.brand }}</span>
      <router-link :to="`/product/${p.id}`" class="font-headline text-lg font-semibold leading-snug hover:text-secondary">{{ p.name }}</router-link>
      <div class="flex items-baseline gap-2"><span class="font-semibold tabular-nums">{{ money(p.price) }}</span><span v-if="p.was" class="text-sm text-on-surface-variant line-through tabular-nums">{{ money(p.was) }}</span></div>
      <span class="text-xs font-semibold" :class="p.stock === 0 ? 'text-error' : p.stock <= 3 ? 'text-warning' : 'text-success'">{{ p.stock === 0 ? 'Out of Stock' : p.stock <= 3 ? `Only ${p.stock} left` : 'In Stock' }}</span>
      <button class="btn-primary mt-3 !py-2.5" :disabled="p.stock === 0" @click="addToCart(p.id)"><span class="icon text-[18px]">shopping_bag</span>{{ p.stock === 0 ? 'Out of Stock' : 'Add to Cart' }}</button>
    </div>
  </article>
</template>
