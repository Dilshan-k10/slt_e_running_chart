import { useState } from 'react'
import HeroBackground from '../../components/home/hero/HeroBackground'
import BrandBadge from '../../components/home/hero/BrandBadge'
import HeroCopy from '../../components/home/hero/HeroCopy'
import EnterDashboardButton from '../../components/home/hero/EnterDashboardButton'
import DashboardOverlay from '../../components/home/hero/DashboardOverlay'
import FeatureStrip from '../../components/home/features/FeatureStrip'
import styles from './HomePage.module.css'

export default function HomePage() {
  const [overlayOpen, setOverlayOpen] = useState(false)

  return (
    <main className={styles.hero}>
      <HeroBackground />

      <header className={styles.nav}>
        <BrandBadge />
      </header>

      <section className={styles.copy} aria-label="Introduction">
        <HeroCopy />
        <div className={styles.cta}>
          <EnterDashboardButton onEnter={() => setOverlayOpen(true)} />
        </div>
      </section>

      <section className={styles.features} aria-label="Features">
        <FeatureStrip />
      </section>

      <DashboardOverlay open={overlayOpen} onClose={() => setOverlayOpen(false)} />
    </main>
  )
}
