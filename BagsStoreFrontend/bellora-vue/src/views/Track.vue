<script setup>
import { ref, computed } from 'vue'
import { state, money } from '../store'
const id = ref(''), phone = ref(''), res = ref(null), err = ref('')
const steps = [['check', 'Order Placed'], ['check', 'Payment Confirmed'], ['check', 'Packaging'], ['local_shipping', 'Out for Delivery'], ['inventory_2', 'Delivered']]
const demo = { id: 'BG-2026-8492', phone: '248128910', region: 'Greater Accra (Accra / Tema)', address: 'East Legon', total: 330, lines: [{ name: 'Structured Leather Satchel', qty: 1 }, { name: 'Aburi Ivory Crossbody', qty: 1 }], placed: Date.now() - 6 * 3600e3 }
function find() {
  const o = [...state.orders, demo].find(x => x.id === id.value.trim().toUpperCase())
  const digits = phone.value.replace(/\D/g, '').slice(-9)
  if (!o || !digits || (o !== demo && o.phone !== digits)) { res.value = null; err.value = 'We couldn’t find that order. Check the ID and phone number from your SMS.'; return }
  err.value = ''; const age = (Date.now() - o.placed) / 3600e3
  res.value = { o, step: o === demo ? 3 : age < 0.1 ? 2 : age < 2 ? 3 : 4 }
}
</script>
<template>
  <div class="mx-auto max-w-3xl px-4 py-12 md:px-8">
    <h1 class="font-headline text-4xl font-semibold">Track Your Order</h1><p class="mt-2 text-sm text-on-surface-variant">Enter the Tracking ID from your SMS and the phone number used at checkout. <span class="opacity-70">(Demo: BG-2026-8492 / 024 812 8910)</span></p>
    <form class="mt-8 grid gap-4 rounded-lg border border-outline-variant bg-surface-container-low p-6 sm:grid-cols-[1fr_1fr_auto] sm:items-end" @submit.prevent="find">
      <div><label class="label">Order Tracking ID</label><input v-model="id" placeholder="BG-2026-0000" class="field" /></div>
      <div><label class="label">Phone Number</label><input v-model="phone" type="tel" placeholder="024 123 4567" class="field" /></div>
      <button class="btn-primary">Track Order</button></form>
    <p v-if="err" class="mt-4 rounded-md bg-error-container px-4 py-3 text-sm text-error">{{ err }}</p>
    <transition name="page"><div v-if="res" class="mt-8 space-y-8 rounded-lg border border-outline-variant p-6">
      <div class="flex flex-wrap items-center justify-between gap-3"><div><div class="font-headline text-2xl font-semibold">Order #{{ res.o.id }}</div><div class="text-xs text-on-surface-variant">{{ res.o.lines.length }} item types • {{ money(res.o.total) }}</div></div><span class="flex items-center gap-1.5 rounded-full bg-warning-container px-4 py-1.5 text-xs font-semibold text-warning"><span class="icon text-[16px]">local_shipping</span>{{ steps[res.step][1] }}</span></div>
      <ol class="relative space-y-6 pl-10"><span class="absolute bottom-3 left-[15px] top-3 w-px bg-outline-variant"></span>
        <li v-for="(s, n) in steps" :key="n" class="relative flex items-center justify-between"><span class="absolute -left-10 flex h-8 w-8 items-center justify-center rounded-full" :class="n <= res.step ? 'bg-primary text-white' : 'bg-surface-container text-on-surface-variant'"><span class="icon text-[18px]">{{ n < res.step ? 'check' : s[0] }}</span></span><span class="text-sm" :class="n <= res.step ? 'font-semibold' : 'text-on-surface-variant'">{{ s[1] }}</span></li></ol>
      <div class="rounded-lg bg-surface-container-low p-4 text-sm"><b>Delivery Destination:</b> {{ res.o.address }}, {{ res.o.region.split(' (')[0] }}</div>
    </div></transition>
  </div>
</template>
