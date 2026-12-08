<script setup>
import { reactive, ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { state, cartLines, subtotal, discount, money, deliveryFee } from '../store'
const router = useRouter()
const regions = ['Greater Accra (Accra / Tema)', 'Ashanti (Kumasi)', 'Central (Cape Coast)', 'Western (Takoradi)', 'Eastern (Koforidua)', 'Northern (Tamale)']
const f = reactive({ name: '', phone: '', email: '', region: regions[0], address: '', notes: '', sms: true, pay: 'momo', network: 'MTN MoMo' })
const errors = ref({}), busy = ref(false)
const fee = computed(() => deliveryFee(f.region))
const total = computed(() => subtotal.value - discount.value + fee.value)
function submit() {
  const e = {}
  if (f.name.trim().length < 2) e.name = 'Enter your full name'
  if (!/^(\+?233|0)\d{9}$/.test(f.phone.replace(/\s/g, ''))) e.phone = 'Enter a valid Ghana number, e.g. 024 123 4567'
  if (f.address.trim().length < 5) e.address = 'Enter your street address or landmark'
  errors.value = e
  if (Object.keys(e).length || !cartLines.value.length) return
  busy.value = true
  setTimeout(() => { // simulate payment prompt; replace with Paystack/Hubtel call
    const id = `BG-2026-${Math.floor(1000 + Math.random() * 9000)}`
    state.orders.unshift({ id, phone: f.phone.replace(/\s/g, '').slice(-9), region: f.region, address: f.address, placed: Date.now(), total: total.value, pay: f.pay === 'momo' ? f.network : 'Card',
      lines: cartLines.value.map(l => ({ name: l.p.name, qty: l.qty, price: l.p.price })), promo: state.promo ? discount.value : 0, fee: fee.value, name: f.name })
    state.cart = []; state.promo = ''
    router.push(`/order-confirmed/${id}`)
  }, 1400)
}
</script>
<template>
  <div class="mx-auto max-w-7xl px-4 py-10 md:px-8">
    <h1 class="font-headline text-4xl font-semibold">Guest Checkout</h1>
    <div v-if="!cartLines.length" class="mt-10 py-20 text-center"><p class="font-headline text-2xl">Your cart is empty</p><router-link to="/shop" class="btn-primary mt-6">Explore Bags</router-link></div>
    <form v-else class="mt-8 grid gap-10 lg:grid-cols-12" novalidate @submit.prevent="submit">
      <div class="space-y-10 lg:col-span-7">
        <section class="space-y-5"><h2 class="font-headline text-2xl font-semibold">1. Contact &amp; Delivery Details</h2>
          <div><label class="label">Full Name *</label><input v-model="f.name" class="field" autocomplete="name" /><p v-if="errors.name" class="mt-1 text-xs text-error">{{ errors.name }}</p></div>
          <div><label class="label">Primary Phone Number (Ghana) *</label><div class="flex gap-2"><span class="field !w-20 text-center">+233</span><input v-model="f.phone" type="tel" placeholder="24 123 4567" class="field" /></div><p v-if="errors.phone" class="mt-1 text-xs text-error">{{ errors.phone }}</p><p v-else class="mt-1 text-xs text-on-surface-variant">Used for your Payment Confirmation SMS and rider delivery updates</p></div>
          <div><label class="label">Email Address (optional)</label><input v-model="f.email" type="email" class="field" /></div>
          <div><label class="label">Delivery Region / City *</label><select v-model="f.region" class="field"><option v-for="r in regions" :key="r">{{ r }}</option></select></div>
          <div><label class="label">Street Address &amp; Nearest Landmark *</label><textarea v-model="f.address" rows="2" class="field"></textarea><p v-if="errors.address" class="mt-1 text-xs text-error">{{ errors.address }}</p></div>
          <div><label class="label">Delivery Notes (optional)</label><input v-model="f.notes" class="field" /></div>
          <label class="flex items-center gap-2 text-sm"><input v-model="f.sms" type="checkbox" class="rounded text-primary focus:ring-primary" />Send me SMS alerts for new bag arrivals &amp; exclusive promos</label>
        </section>
        <section class="space-y-4"><div class="flex items-center justify-between"><h2 class="font-headline text-2xl font-semibold">2. Payment Method</h2><span class="flex items-center gap-1 text-xs font-semibold text-success"><span class="icon text-[16px]">lock</span>100% Encrypted Checkout</span></div>
          <label v-for="o in [['momo','Mobile Money (MTN MoMo, Telecel Cash, AT Money)','Instant USSD prompt on your phone • Powered by Paystack / Hubtel','smartphone'],['card','Debit / Credit Card (Visa, Mastercard)','Secured 3D-Secure card processing • Powered by Paystack / Hubtel','credit_card']]" :key="o[0]" class="flex cursor-pointer items-start gap-4 rounded-lg border p-4 transition-colors" :class="f.pay === o[0] ? 'border-primary bg-surface-container-low' : 'border-outline-variant'">
            <input v-model="f.pay" type="radio" :value="o[0]" class="mt-1 text-primary focus:ring-primary" /><span class="icon text-primary">{{ o[3] }}</span><span><b class="text-sm">{{ o[1] }}</b><br><span class="text-xs text-on-surface-variant">{{ o[2] }}</span></span></label>
          <select v-if="f.pay === 'momo'" v-model="f.network" class="field"><option>MTN MoMo</option><option>Telecel Cash</option><option>AT Money</option></select>
        </section>
      </div>
      <aside class="lg:col-span-5"><div class="sticky top-24 space-y-4 rounded-lg border border-outline-variant bg-surface-container-low p-6">
        <h2 class="font-headline text-2xl font-semibold">Order Summary</h2>
        <div v-for="l in cartLines" :key="l.id" class="flex gap-3"><img :src="l.p.images[0]" alt="" class="h-16 w-16 rounded-md object-cover" /><div class="flex-1 text-sm"><div class="font-semibold">{{ l.p.name }}</div><div class="text-xs text-on-surface-variant">Qty: {{ l.qty }} • {{ l.p.color }}</div></div><span class="text-sm tabular-nums">{{ money(l.p.price * l.qty) }}</span></div>
        <dl class="space-y-2 border-t border-outline-variant pt-4 text-sm"><div class="flex justify-between"><dt class="text-on-surface-variant">Subtotal</dt><dd class="tabular-nums">{{ money(subtotal) }}</dd></div><div v-if="discount" class="flex justify-between text-success"><dt>Promo ({{ state.promo }})</dt><dd class="tabular-nums">-{{ money(discount) }}</dd></div><div class="flex justify-between"><dt class="text-on-surface-variant">Delivery</dt><dd class="tabular-nums">{{ money(fee) }}</dd></div></dl>
        <div class="flex justify-between border-t border-outline-variant pt-4"><span class="font-semibold">Total to Pay</span><span class="text-xl font-semibold tabular-nums">{{ money(total) }}</span></div>
        <button class="btn-primary w-full" :disabled="busy"><span v-if="busy" class="icon animate-spin">progress_activity</span>{{ busy ? 'Waiting for payment prompt…' : `Pay ${money(total)}` }}</button>
      </div></aside>
    </form>
  </div>
</template>
