import { useState } from 'react'
import { useAuth } from '../../auth/authContext'
import HeroBackground from '../../components/home/hero/HeroBackground'
import BrandBadge from '../../components/home/hero/BrandBadge'
import HeroCopy from '../../components/home/hero/HeroCopy'
import EnterDashboardButton from '../../components/home/hero/EnterDashboardButton'
import DashboardOverlay from '../../components/home/hero/DashboardOverlay'
import FeatureStrip from '../../components/home/features/FeatureStrip'
import LoginDialog from '../../components/login/LoginDialog'
import styles from './HomePage.module.css'

export default function HomePage() {
  const { status } = useAuth()
  const [overlayOpen, setOverlayOpen] = useState(false)
  const [loginOpen, setLoginOpen] = useState(false)

  const handleEnter = () => {
    if (status === 'signedIn') setOverlayOpen(true)
    else setLoginOpen(true)
  }

  return (
    <main className={styles.hero}>
      <HeroBackground />

      <header className={styles.nav}>
        <BrandBadge />
      </header>

      <section className={styles.copy} aria-label="Introduction">
        <HeroCopy />
        <div className={styles.cta}>
          <EnterDashboardButton onEnter={handleEnter} />
        </div>
      </section>

      <section className={styles.features} aria-label="Features">
        <FeatureStrip />
      </section>

      <DashboardOverlay open={overlayOpen} />
      <LoginDialog open={loginOpen} onClose={() => setLoginOpen(false)} />
    </main>
  )
}
