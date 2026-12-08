<script setup>
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import ProductCard from '../components/ProductCard.vue'
import { products } from '../data/products'
const route = useRoute(), router = useRouter()
const set = (k, v) => router.replace({ query: { ...route.query, [k]: v || undefined } })
const cats = ['Casual', 'Office/Work', 'Evening/Party', 'Travel', 'Luxury']
const types = ['Tote', 'Crossbody', 'Clutch', 'Satchel', 'Backpack', 'Shoulder Bag', 'Hobo']
const inStock = ref(false), show = ref(false)
const list = computed(() => {
  const { cat, type, q, sort, deals } = route.query
  let l = products.filter(p => (!cat || p.cat === cat) && (!type || p.type === type) && (!inStock.value || p.stock > 0) && (!deals || p.was) && (!q || (p.name + p.brand + p.type).toLowerCase().includes(q.toLowerCase())))
  const s = { low: (a, b) => a.price - b.price, high: (a, b) => b.price - a.price, pop: (a, b) => b.reviews - a.reviews }[sort]
  return s ? [...l].sort(s) : l
})
</script>
<template>
  <div class="mx-auto max-w-7xl px-4 py-10 md:px-8">
    <h1 class="font-headline text-4xl font-semibold">All Ladies' Bags</h1>
    <p class="mt-1 text-sm text-on-surface-variant">{{ list.length }} bags found</p>
    <div class="mt-8 grid gap-10 lg:grid-cols-[240px_1fr]">
      <aside>
        <button class="btn-outline mb-4 w-full lg:hidden" @click="show = !show"><span class="icon">tune</span>Filters</button>
        <div :class="show ? 'block' : 'hidden lg:block'" class="space-y-7">
          <div><h3 class="label">Categories</h3>
            <button class="block w-full py-1.5 text-left text-sm" :class="!route.query.cat ? 'font-semibold text-primary' : 'text-on-surface-variant'" @click="set('cat')">All Products</button>
            <button v-for="c in cats" :key="c" class="block w-full py-1.5 text-left text-sm" :class="route.query.cat === c ? 'font-semibold text-primary' : 'text-on-surface-variant hover:text-primary'" @click="set('cat', c)">{{ c }}</button></div>
          <div><h3 class="label">Bag Type</h3>
            <div class="flex flex-wrap gap-2"><button v-for="t in types" :key="t" class="rounded-full border px-3 py-1.5 text-xs font-semibold transition-colors" :class="route.query.type === t ? 'border-primary bg-primary text-white' : 'border-outline-variant hover:border-primary'" @click="set('type', route.query.type === t ? '' : t)">{{ t }}</button></div></div>
          <label class="flex items-center gap-2 text-sm"><input v-model="inStock" type="checkbox" class="rounded text-primary focus:ring-primary" />In-Stock Only</label>
          <button class="text-sm font-semibold text-secondary hover:underline" @click="router.replace({ query: {} }); inStock = false">Clear All</button>
        </div>
      </aside>
      <div>
        <div class="mb-6 flex justify-end"><label class="flex items-center gap-2 text-sm text-on-surface-variant">Sort by:
          <select class="field !w-auto !py-2" :value="route.query.sort || ''" @change="set('sort', $event.target.value)"><option value="">Newest</option><option value="low">Price: Low to High</option><option value="high">Price: High to Low</option><option value="pop">Most Popular</option></select></label></div>
        <div v-if="list.length" class="grid grid-cols-2 gap-x-5 gap-y-10 xl:grid-cols-3"><ProductCard v-for="p in list" :key="p.id" :p="p" /></div>
        <div v-else class="rounded-lg bg-surface-container-low py-20 text-center"><p class="font-headline text-2xl">No bags match your filters</p><button class="btn-primary mt-6" @click="router.replace({ query: {} })">Clear filters</button></div>
      </div>
    </div>
  </div>
</template>
