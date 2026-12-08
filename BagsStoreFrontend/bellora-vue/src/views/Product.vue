<script setup>
import { computed, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import ProductCard from '../components/ProductCard.vue'
import { byId, money, addToCart, toggleWish, isWished } from '../store'
import { products } from '../data/products'
const route = useRoute()
const p = computed(() => byId(route.params.id))
const img = ref(0), qty = ref(1), tab = ref('Description')
watch(() => route.params.id, () => { img.value = 0; qty.value = 1 })
const related = computed(() => products.filter(x => x.id !== p.value?.id).slice(0, 4))
</script>
<template>
  <div v-if="p" class="mx-auto max-w-7xl px-4 py-8 md:px-8">
    <nav class="mb-6 text-xs text-on-surface-variant"><router-link to="/" class="hover:text-primary">Home</router-link> / <router-link to="/shop" class="hover:text-primary">Bags</router-link> / {{ p.name }}</nav>
    <div class="grid gap-10 lg:grid-cols-12">
      <div class="flex flex-col-reverse gap-4 lg:col-span-7 lg:flex-row">
        <div class="flex gap-3 lg:flex-col"><button v-for="(im, n) in p.images" :key="n" class="h-20 w-20 overflow-hidden rounded-md border-2 transition-colors" :class="img === n ? 'border-primary' : 'border-transparent'" @click="img = n"><img :src="im" alt="" class="h-full w-full object-cover" /></button></div>
        <div class="relative aspect-square flex-1 overflow-hidden rounded-lg bg-surface-container"><transition name="page" mode="out-in"><img :key="img" :src="p.images[img]" :alt="p.name" class="h-full w-full object-cover" /></transition></div>
      </div>
      <div class="flex flex-col gap-5 lg:col-span-5">
        <div><span class="eyebrow">{{ p.brand }}</span><h1 class="mt-2 font-headline text-[32px] font-semibold leading-tight">{{ p.name }}</h1></div>
        <div class="flex items-center gap-2 text-sm"><span class="flex text-star-gold"><span v-for="s in 5" :key="s" class="icon icon-fill text-[18px]">star</span></span><span class="text-on-surface-variant">({{ p.reviews }} reviews)</span></div>
        <div class="flex items-baseline gap-3"><span class="text-2xl font-semibold tabular-nums">{{ money(p.price) }}</span><template v-if="p.was"><span class="text-on-surface-variant line-through tabular-nums">{{ money(p.was) }}</span><span class="rounded-full bg-success-container px-2.5 py-0.5 text-xs font-semibold text-success">Save {{ Math.round((1 - p.price / p.was) * 100) }}%</span></template></div>
        <p class="text-sm"><span class="font-semibold">Color:</span> {{ p.color }}</p>
        <div class="flex items-center gap-4">
          <div class="flex items-center rounded-full border border-outline-variant"><button class="flex h-11 w-11 items-center justify-center" @click="qty = Math.max(1, qty - 1)"><span class="icon">remove</span></button><span class="w-8 text-center font-semibold tabular-nums">{{ qty }}</span><button class="flex h-11 w-11 items-center justify-center" @click="qty = Math.min(p.stock, qty + 1)"><span class="icon">add</span></button></div>
          <span class="text-sm font-semibold" :class="p.stock === 0 ? 'text-error' : p.stock <= 3 ? 'text-warning' : 'text-success'">{{ p.stock === 0 ? 'Out of stock' : p.stock <= 3 ? `Only ${p.stock} left in stock` : `${p.stock} in stock` }}</span>
        </div>
        <div class="flex gap-3"><button class="btn-primary flex-1" :disabled="p.stock === 0" @click="addToCart(p.id, qty)"><span class="icon">shopping_bag</span>Add to Cart</button>
          <button class="flex h-12 w-12 items-center justify-center rounded-full border border-primary" aria-label="Save" @click="toggleWish(p.id)"><span class="icon text-primary" :class="{ 'icon-fill': isWished(p.id) }">favorite</span></button></div>
        <ul class="space-y-3 rounded-lg bg-surface-container-low p-5 text-sm">
          <li class="flex gap-3"><span class="icon text-primary">local_shipping</span><span><b>Delivery across Ghana</b><br><span class="text-on-surface-variant">Greater Accra &amp; all 16 regions</span></span></li>
          <li class="flex gap-3"><span class="icon text-primary">payments</span><span><b>Secure payment</b><br><span class="text-on-surface-variant">Mobile Money (MTN, Telecel, AT) &amp; Visa / Mastercard</span></span></li>
          <li class="flex gap-3"><span class="icon text-primary">autorenew</span><span><b>Damaged on arrival?</b><br><span class="text-on-surface-variant">Report within 48 hours for instant replacement.</span></span></li>
        </ul>
      </div>
    </div>
    <div class="mt-14 max-w-3xl">
      <div class="flex gap-6 border-b border-outline-variant"><button v-for="t in ['Description','Delivery and Returns']" :key="t" class="-mb-px border-b-2 pb-3 text-sm font-semibold transition-colors" :class="tab === t ? 'border-primary text-primary' : 'border-transparent text-on-surface-variant'" @click="tab = t">{{ t }}</button></div>
      <p v-if="tab === 'Description'" class="pt-5 leading-relaxed text-on-surface-variant">{{ p.desc }}</p>
      <div v-else class="space-y-2 pt-5 text-sm text-on-surface-variant"><p><b class="text-on-surface">Greater Accra:</b> 1–3 business days via Bellora dispatch rider</p><p><b class="text-on-surface">Other Regions:</b> 3–7 business days • 48-hour damaged item return policy</p></div>
    </div>
    <div class="mt-14 flex items-center justify-between rounded-lg bg-surface-container-low p-6"><div><div class="font-headline text-2xl font-semibold">{{ p.rating }} / 5 <span class="text-sm font-body font-normal text-on-surface-variant">from {{ p.reviews }} verified reviews</span></div></div><router-link :to="`/review/${p.id}`" class="btn-outline">Write a Review</router-link></div>
    <h2 class="mb-6 mt-16 font-headline text-3xl font-semibold">You may also like</h2>
    <div class="grid grid-cols-2 gap-x-5 gap-y-10 lg:grid-cols-4"><ProductCard v-for="r in related" :key="r.id" :p="r" /></div>
  </div>
  <div v-else class="py-32 text-center"><p class="font-headline text-3xl">Bag not found</p><router-link to="/shop" class="btn-primary mt-6">Explore All Bags</router-link></div>
</template>
