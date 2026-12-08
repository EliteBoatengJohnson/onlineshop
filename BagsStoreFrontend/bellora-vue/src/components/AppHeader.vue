<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { cartCount, state } from '../store'
const open = ref(false), router = useRouter(), q = ref(''), searching = ref(false)
const nav = [['Shop', '/shop'], ['New In', '/shop?sort=new'], ['Deals', '/shop?deals=1'], ['Track Order', '/track']]
const go = () => { router.push({ path: '/shop', query: { q: q.value } }); searching.value = false; open.value = false }
</script>
<template>
  <div class="bg-primary px-4 py-2 text-center text-xs font-semibold tracking-wide text-on-primary">Delivery across Ghana • Pay with Mobile Money &amp; Card • Free SMS Order Updates</div>
  <header class="sticky top-0 z-40 border-b border-outline-variant bg-surface/95 backdrop-blur">
    <div class="mx-auto flex h-16 max-w-7xl items-center justify-between gap-4 px-4 md:px-8">
      <router-link to="/" class="flex shrink-0 items-center gap-2.5">
        <span class="inline-flex h-8 w-8 items-center justify-center rounded-full bg-primary font-headline text-on-primary">B</span>
        <span class="flex flex-col leading-none"><span class="font-headline text-[22px] font-semibold tracking-tight">Bellora</span><span class="text-[11px] font-semibold uppercase tracking-widest text-on-surface-variant">Ghana</span></span>
      </router-link>
      <nav class="hidden items-center gap-8 md:flex">
        <router-link v-for="n in nav" :key="n[0]" :to="n[1]" class="text-xs font-semibold uppercase tracking-wider hover:text-secondary">{{ n[0] }}</router-link>
      </nav>
      <div class="flex items-center gap-1">
        <form v-if="searching" @submit.prevent="go" class="hidden sm:block"><input v-model="q" autofocus placeholder="Search bags…" class="field !w-48 !py-2" @blur="searching = false" /></form>
        <button aria-label="Search" class="flex h-10 w-10 items-center justify-center rounded-full hover:bg-surface-container-low" @click="searching = !searching"><span class="icon text-[22px]">search</span></button>
        <router-link to="/wishlist" aria-label="Saved bags" class="relative flex h-10 w-10 items-center justify-center rounded-full hover:bg-surface-container-low">
          <span class="icon text-[22px]">favorite</span>
          <span v-if="state.wishlist.length" class="absolute right-0.5 top-0.5 flex h-4 min-w-4 items-center justify-center rounded-full bg-primary px-1 text-[11px] font-semibold text-on-primary">{{ state.wishlist.length }}</span>
        </router-link>
        <router-link to="/cart" aria-label="Cart" class="relative flex h-10 w-10 items-center justify-center rounded-full hover:bg-surface-container-low">
          <span class="icon text-[22px]">shopping_bag</span>
          <span v-if="cartCount" class="absolute right-0.5 top-0.5 flex h-4 min-w-4 items-center justify-center rounded-full bg-primary px-1 text-[11px] font-semibold text-on-primary">{{ cartCount }}</span>
        </router-link>
        <button class="flex h-10 w-10 items-center justify-center rounded-full hover:bg-surface-container-low md:hidden" aria-label="Menu" @click="open = !open"><span class="icon text-[24px]">{{ open ? 'close' : 'menu' }}</span></button>
      </div>
    </div>
    <transition name="page">
      <div v-if="open" class="border-t border-outline-variant bg-surface px-4 py-4 md:hidden">
        <form @submit.prevent="go" class="mb-3"><input v-model="q" placeholder="Search bags…" class="field" /></form>
        <router-link v-for="n in nav" :key="n[0]" :to="n[1]" class="block py-3 text-sm font-semibold uppercase tracking-wider" @click="open = false">{{ n[0] }}</router-link>
      </div>
    </transition>
  </header>
</template>
