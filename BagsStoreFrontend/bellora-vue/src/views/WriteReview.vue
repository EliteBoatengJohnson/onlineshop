<script setup>
import { reactive, ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import { byId } from '../store'
import { products } from '../data/products'
const route = useRoute()
const p = computed(() => byId(route.params.id) || products[0])
const f = reactive({ rating: 5, title: '', text: '', name: '', ref: '' }), done = ref(false)
const words = ['', 'Poor', 'Fair', 'Good', 'Very good', 'Loved it!']
</script>
<template>
  <div class="mx-auto max-w-2xl px-4 py-12 md:px-8">
    <div v-if="done" class="rounded-xl border border-outline-variant py-20 text-center"><span class="icon icon-fill text-5xl text-success">check_circle</span><h1 class="mt-3 font-headline text-3xl font-semibold">Thank you for your review!</h1><router-link :to="`/product/${p.id}`" class="btn-primary mt-6">Back to the bag</router-link></div>
    <template v-else><h1 class="font-headline text-4xl font-semibold">Write a Review</h1>
      <div class="mt-6 flex items-center gap-4 rounded-lg bg-surface-container-low p-4"><img :src="p.images[0]" alt="" class="h-16 w-16 rounded-md object-cover" /><div><p class="text-xs text-on-surface-variant">Reviewing this item</p><p class="font-headline text-lg font-semibold">{{ p.name }}</p></div></div>
      <form class="mt-8 space-y-5" @submit.prevent="done = true">
        <div><label class="label">Your Rating</label><div class="flex items-center gap-1"><button v-for="s in 5" :key="s" type="button" :aria-label="`${s} stars`" @click="f.rating = s"><span class="icon text-[32px] text-star-gold" :class="{ 'icon-fill': s <= f.rating }">star</span></button><span class="ml-3 text-sm text-on-surface-variant">{{ f.rating }}/5 — {{ words[f.rating] }}</span></div></div>
        <div><label class="label">Review Title</label><input v-model="f.title" class="field" /></div>
        <div><label class="label">Your Review</label><textarea v-model="f.text" rows="4" required class="field"></textarea></div>
        <div><label class="label">Your Display Name</label><input v-model="f.name" required class="field" /></div>
        <div><label class="label">Phone Number or Order Tracking ID</label><input v-model="f.ref" class="field" /><p class="mt-1 text-xs text-on-surface-variant">Optional — used only to add a 'Verified Buyer' badge. Never shown publicly.</p></div>
        <div class="flex gap-3"><button class="btn-primary">Submit Review</button><router-link :to="`/product/${p.id}`" class="btn-outline">Cancel</router-link></div>
      </form></template>
  </div>
</template>
