import { useEffect, type CSSProperties } from 'react'
import { useNavigate } from 'react-router'
import { OVERLAY_DURATION_MS, ROUTES } from '../../../constants/routes'
import styles from './DashboardOverlay.module.css'

interface DashboardOverlayProps {
  open: boolean
}

export default function DashboardOverlay({ open }: DashboardOverlayProps) {
  const navigate = useNavigate()

  useEffect(() => {
    if (!open) return

    const timer = window.setTimeout(() => navigate(ROUTES.dashboard), OVERLAY_DURATION_MS)
    return () => window.clearTimeout(timer)
  }, [open, navigate])

  // The bar fills slightly before the timer fires, like the design.
  const barStyle = { '--bar-duration': `${OVERLAY_DURATION_MS - 100}ms` } as CSSProperties

  return (
    <div
      className={`${styles.overlay} ${open ? styles.open : ''}`}
      role="status"
      aria-live="polite"
      aria-hidden={!open}
      inert={!open}
    >
      <div>
        <p className={styles.title}>Opening your dashboard…</p>
        <div className={styles.bar} style={barStyle}>
          <i />
        </div>
      </div>
    </div>
  )
}
