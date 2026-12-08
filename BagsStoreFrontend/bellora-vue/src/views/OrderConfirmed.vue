<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { state, money, notify } from '../store'
const route = useRoute()
const o = computed(() => state.orders.find(x => x.id === route.params.id))
const copy = () => { navigator.clipboard?.writeText(route.params.id); notify('Tracking ID copied') }
</script>
<template>
  <div class="bg-surface-container-low px-4 py-14"><div class="mx-auto flex max-w-2xl flex-col items-center gap-6 rounded-xl border border-outline-variant bg-surface p-8 text-center md:p-10">
    <span class="flex h-16 w-16 items-center justify-center rounded-full bg-success-container text-success"><span class="icon icon-fill text-[34px]">check_circle</span></span>
    <div><h1 class="font-headline text-[28px] font-semibold md:text-4xl">Thank You! Your Order Is Confirmed.</h1><p class="mt-2 text-sm text-on-surface-variant">We're preparing your Bellora bags for dispatch in Accra.</p></div>
    <div class="flex w-full flex-col items-center justify-between gap-3 rounded-lg border border-outline-variant bg-surface-container-low p-4 sm:flex-row"><span class="font-semibold tabular-nums">Order Tracking ID: {{ $route.params.id }}</span><button class="inline-flex items-center gap-1.5 rounded-full border border-outline-variant bg-surface px-4 py-1.5 text-xs font-semibold text-primary hover:border-primary" @click="copy"><span class="icon text-[16px]">content_copy</span>Copy</button></div>
    <div class="flex w-full items-start gap-3 rounded-lg border border-outline-variant bg-success-container/60 p-4 text-left"><span class="icon mt-0.5 text-success">sms</span><p class="text-sm">A Payment Confirmation SMS with your receipt and tracking ID has been sent to <b>+233 {{ o ? o.phone.slice(0, 2) + ' *** ' + o.phone.slice(-4) : '** *** ****' }}</b>.</p></div>
    <div v-if="o" class="w-full space-y-3 border-t border-outline-variant pt-5 text-left text-sm">
      <div v-for="l in o.lines" :key="l.name" class="flex justify-between"><span class="text-on-surface-variant">{{ l.name }} × {{ l.qty }}</span><span class="font-medium tabular-nums">{{ money(l.price * l.qty) }}</span></div>
      <div v-if="o.promo" class="flex justify-between text-success"><span>Promo Discount (WELCOME10)</span><span class="tabular-nums">-{{ money(o.promo) }}</span></div>
      <div class="flex justify-between"><span class="text-on-surface-variant">Delivery</span><span class="tabular-nums">{{ money(o.fee) }}</span></div>
      <div class="flex justify-between border-t border-outline-variant pt-3 text-base"><b>Total Paid ({{ o.pay }})</b><b class="tabular-nums">{{ money(o.total) }}</b></div>
      <p class="text-xs text-on-surface-variant">Estimated delivery: <b>{{ o.region.startsWith('Greater') ? 'Greater Accra: 1–3 business days' : 'Other regions: 3–7 business days' }}</b></p>
    </div>
    <div class="flex w-full flex-col justify-center gap-3 pt-2 sm:flex-row"><router-link to="/track" class="btn-primary">Track Your Order →</router-link><router-link to="/shop" class="btn-outline">Continue Shopping</router-link></div>
  </div></div>
</template>
