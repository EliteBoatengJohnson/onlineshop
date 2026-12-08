export default {
  content: ['./index.html', './src/**/*.{vue,js}'],
  theme: { extend: {
    colors: {
      primary:'#4B2E1E','on-primary':'#FFFFFF','primary-container':'#F3ECE4',secondary:'#7A4F35',
      surface:'#FFFFFF','on-surface':'#1C1917','surface-container-low':'#FAF7F2','surface-container':'#F3ECE4',
      'on-surface-variant':'#6B625B','outline-variant':'#E6DDD3',
      success:'#2E7D32','success-container':'#E8F5E9',warning:'#C77700','warning-container':'#FFF3E0',
      error:'#B3261E','error-container':'#FDECEA','star-gold':'#D99B26' },
    fontFamily: { display:['"Playfair Display"','serif'], headline:['"Playfair Display"','serif'], body:['"Plus Jakarta Sans"','sans-serif'] },
    borderRadius: { sm:'6px', DEFAULT:'8px', md:'12px', lg:'16px', xl:'24px' },
    transitionDuration: { state:'150ms', surface:'250ms' }
  } }
}
