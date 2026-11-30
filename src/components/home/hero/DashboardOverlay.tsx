import { useEffect, useState, type CSSProperties } from 'react'
import { DASHBOARD_URL, OVERLAY_DURATION_MS } from '../../../constants/routes'
import styles from './DashboardOverlay.module.css'

interface DashboardOverlayProps {
  open: boolean
  onClose: () => void
}

/**
 * Full-screen "Opening your dashboard…" overlay with a loading bar.
 * After OVERLAY_DURATION_MS it navigates to DASHBOARD_URL. If no URL is
 * configured it switches to preview mode with a "Back" button.
 */
export default function DashboardOverlay({ open, onClose }: DashboardOverlayProps) {
  const [preview, setPreview] = useState(false)

  useEffect(() => {
    if (!open) return

    const timer = window.setTimeout(() => {
      if (DASHBOARD_URL) {
        window.location.assign(DASHBOARD_URL)
      } else {
        setPreview(true)
      }
    }, OVERLAY_DURATION_MS)

    return () => window.clearTimeout(timer)
  }, [open])

  const handleBack = () => {
    setPreview(false)
    onClose()
  }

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
        <p className={styles.title}>{preview ? 'Preview mode' : 'Opening your dashboard…'}</p>
        <div className={styles.bar} style={barStyle}>
          <i />
        </div>

        {preview && (
          <div className={styles.note}>
            Set <b>VITE_DASHBOARD_URL</b> in <code>.env.local</code> to your dashboard address to
            open the real app.
            <br />
            <button type="button" className={styles.back} onClick={handleBack} autoFocus>
              Back to welcome page
            </button>
          </div>
        )}
      </div>
    </div>
  )
}
