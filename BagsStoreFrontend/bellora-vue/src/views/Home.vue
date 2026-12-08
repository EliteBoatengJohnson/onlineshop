<script setup>
import HeroSlider from '../components/HeroSlider.vue'
import ProductCard from '../components/ProductCard.vue'
import { products, categories, reviews, IMG } from '../data/products'
import { ref } from 'vue'
const newIn = products.filter(p => p.isNew).slice(0, 4)
const styles = [['Work Edit', 'Structured silhouettes for the office', IMG.work, 'Office/Work'], ['Casual Picks', 'Effortless everyday crossbodies', IMG.casual, 'Casual'], ['Evening Collection', 'Refined clutches for special nights', IMG.evening, 'Evening/Party']]
const phone = ref(''), subbed = ref(false)
</script>
<template>
  <HeroSlider />
  <section class="border-b border-outline-variant bg-surface-container-low">
    <div class="mx-auto grid max-w-7xl gap-4 px-4 py-6 sm:grid-cols-3 md:px-8">
      <div v-for="t in [['diamond','Premium Quality','Genuine leather, gold-tone hardware'],['local_shipping','Nationwide Delivery','Accra in 1–3 days, all 16 regions'],['payments','Mobile Money & Card','MTN, Telecel, AT, Visa & Mastercard']]" :key="t[0]" class="flex items-center gap-3">
        <span class="flex h-11 w-11 items-center justify-center rounded-full bg-surface-container text-primary"><span class="icon">{{ t[0] }}</span></span>
        <div><div class="text-sm font-semibold">{{ t[1] }}</div><div class="text-xs text-on-surface-variant">{{ t[2] }}</div></div>
      </div>
    </div>
  </section>

  <section class="mx-auto max-w-7xl px-4 py-16 md:px-8">
    <div v-reveal class="mb-8 flex items-end justify-between"><h2 class="font-headline text-[28px] font-semibold md:text-4xl">Shop by Category</h2><router-link to="/shop" class="text-sm font-semibold text-secondary hover:underline">View All →</router-link></div>
    <div class="grid grid-cols-2 gap-6 sm:grid-cols-3 lg:grid-cols-5">
      <router-link v-for="(c, n) in categories" :key="c.name" v-reveal="n * 80" :to="`/shop?type=${c.type}`" class="group flex flex-col items-center gap-3 text-center">
        <span class="aspect-square w-full overflow-hidden rounded-full bg-surface-container"><img :src="c.img" :alt="c.name" loading="lazy" class="h-full w-full object-cover transition-transform duration-700 group-hover:scale-110" /></span>
        <span class="text-sm font-semibold">{{ c.name }}</span>
      </router-link>
    </div>
  </section>

  <section class="bg-surface-container-low">
    <div class="mx-auto max-w-7xl px-4 py-16 md:px-8">
      <div v-reveal class="mb-8 flex items-end justify-between"><h2 class="font-headline text-[28px] font-semibold md:text-4xl">New Arrivals</h2><router-link to="/shop?sort=new" class="text-sm font-semibold text-secondary hover:underline">View All →</router-link></div>
      <div class="grid grid-cols-2 gap-x-5 gap-y-10 lg:grid-cols-4"><div v-for="(p, n) in newIn" :key="p.id" v-reveal="n * 90"><ProductCard :p="p" /></div></div>
    </div>
  </section>

  <section class="relative overflow-hidden">
    <img :src="IMG.shelf" alt="" loading="lazy" class="absolute inset-0 h-full w-full object-cover" />
    <div class="absolute inset-0 bg-primary/75"></div>
    <div v-reveal class="relative mx-auto max-w-3xl px-4 py-24 text-center text-white">
      <h2 class="font-display text-4xl font-semibold md:text-5xl">Every Bag Tells a Story.</h2>
      <p class="mx-auto mt-4 max-w-xl text-white/85">From Accra workdays to Kumasi weekend celebrations, discover handcrafted pieces designed for every chapter.</p>
      <router-link to="/shop" class="btn mt-8 bg-white text-primary hover:bg-surface-container">Explore Collection →</router-link>
    </div>
  </section>

  <section class="mx-auto max-w-7xl px-4 py-16 md:px-8">
    <div v-reveal class="mb-8 flex items-end justify-between"><h2 class="font-headline text-[28px] font-semibold md:text-4xl">Shop by Style</h2></div>
    <div class="grid gap-6 md:grid-cols-3">
      <router-link v-for="(s, n) in styles" :key="s[0]" v-reveal="n * 100" :to="`/shop?cat=${s[3]}`" class="group relative block aspect-[4/5] overflow-hidden rounded-lg">
        <img :src="s[2]" :alt="s[0]" loading="lazy" class="absolute inset-0 h-full w-full object-cover transition-transform duration-700 group-hover:scale-105" />
        <div class="absolute inset-0 bg-gradient-to-t from-[#1C1917]/75 to-transparent"></div>
        <div class="absolute bottom-0 flex w-full items-end justify-between p-6 text-white"><div><div class="font-headline text-2xl font-semibold">{{ s[0] }}</div><div class="text-sm text-white/80">{{ s[1] }}</div></div><span class="icon transition-transform group-hover:translate-x-1">arrow_forward</span></div>
      </router-link>
    </div>
  </section>

  <section class="bg-surface-container-low">
    <div class="mx-auto max-w-7xl px-4 py-16 md:px-8">
      <h2 v-reveal class="mb-8 font-headline text-[28px] font-semibold md:text-4xl">What Our Customers Say</h2>
      <div class="grid gap-6 md:grid-cols-3">
        <figure v-for="(r, n) in reviews" :key="r.name" v-reveal="n * 100" class="rounded-lg border border-outline-variant bg-surface p-6">
          <div class="mb-3 flex text-star-gold"><span v-for="s in 5" :key="s" class="icon icon-fill text-[18px]">star</span></div>
          <blockquote class="text-sm leading-relaxed">“{{ r.text }}”</blockquote>
          <figcaption class="mt-4 flex items-center gap-2 text-sm"><span class="font-semibold">{{ r.name }}</span><span class="flex items-center gap-1 text-xs text-success"><span class="icon text-[16px]">verified</span>Verified Buyer</span></figcaption>
        </figure>
      </div>
    </div>
  </section>

  <section class="bg-primary text-white">
    <div v-reveal class="mx-auto flex max-w-7xl flex-col items-center justify-between gap-6 px-4 py-14 md:flex-row md:px-8">
      <div><h2 class="font-headline text-3xl font-semibold">Join Our VIP Drop List</h2><p class="mt-1 text-sm text-white/80">Instant SMS alerts for new bag arrivals &amp; exclusive promos across Ghana.</p></div>
      <p v-if="subbed" class="font-semibold">You're on the list — we'll text you soon. ✓</p>
      <form v-else class="flex w-full max-w-md gap-2" @submit.prevent="subbed = phone.length > 8"><input v-model="phone" type="tel" placeholder="024 123 4567" class="w-full rounded-full border-0 px-5 py-3 text-sm text-on-surface outline-none" /><button class="btn shrink-0 bg-white text-primary hover:bg-surface-container">Subscribe</button></form>
    </div>
  </section>
</template>
