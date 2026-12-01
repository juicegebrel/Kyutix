// Tailwind theme for Kyutix (loaded right after the Tailwind Play CDN script in App.razor).
tailwind.config = {
  theme: {
    extend: {
      colors: {
        blush: {
          50: '#fff5f9', 100: '#ffe8f1', 200: '#ffd1e3', 300: '#ffb0cf', 400: '#ff86b5',
          500: '#ff5c9d', 600: '#ee3d85', 700: '#c92a6c', 800: '#9c2255', 900: '#6d1a3d',
        },
        lilac: { 50: '#faf6ff', 100: '#f3eaff', 200: '#e4d3ff', 300: '#cfb2ff', 400: '#b78cff', 500: '#9b66f5' },
        peach: { 50: '#fff8f3', 100: '#fff0e8', 200: '#ffdcca', 300: '#ffc3a6' },
        mint: { 100: '#e2fbf1', 200: '#c2f4e0', 500: '#3fbf8f', 700: '#1f7a58' },
        plum: { 600: '#7a3a68', 700: '#5b2a4e', 800: '#43203a', 900: '#2f1628' },
      },
      fontFamily: {
        display: ['Fredoka', 'ui-rounded', '"Hiragino Maru Gothic ProN"', 'system-ui', 'sans-serif'],
        sans: ['Nunito', 'ui-rounded', 'system-ui', '-apple-system', '"Segoe UI"', 'sans-serif'],
      },
      boxShadow: {
        card: '0 6px 0 0 #ffe0ee',
        soft: '0 14px 30px -12px rgba(255, 92, 157, 0.45)',
        btn: '0 4px 0 0 #c92a6c',
        'btn-soft': '0 4px 0 0 #ffc4dc',
        'btn-lilac': '0 4px 0 0 #b78cff',
      },
      keyframes: {
        float: { '0%,100%': { transform: 'translateY(0) rotate(var(--r, 0deg))' }, '50%': { transform: 'translateY(-10px) rotate(var(--r, 0deg))' } },
        wiggle: { '0%,100%': { transform: 'rotate(-6deg)' }, '50%': { transform: 'rotate(6deg)' } },
        twinkle: { '0%,100%': { opacity: '0.35', transform: 'scale(0.85)' }, '50%': { opacity: '1', transform: 'scale(1.15)' } },
        pop: { '0%': { transform: 'scale(0.9)', opacity: '0' }, '100%': { transform: 'scale(1)', opacity: '1' } },
      },
      animation: {
        float: 'float 5s ease-in-out infinite',
        wiggle: 'wiggle 1.6s ease-in-out infinite',
        twinkle: 'twinkle 2.6s ease-in-out infinite',
        pop: 'pop .35s ease-out both',
      },
    },
  },
};
