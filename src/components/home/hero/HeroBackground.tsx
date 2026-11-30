import { useRef } from 'react'
import heroBg from '../../../assets/hero-bg.jpg'
import { useParallax } from '../../../hooks/useParallax'
import styles from './HeroBackground.module.css'

/**
 * Full-bleed hero image with a slow zoom-out ("push"), a gradient shade
 * for text contrast, and a subtle mouse parallax.
 */
export default function HeroBackground() {
  const imgRef = useRef<HTMLImageElement>(null)
  useParallax(imgRef, { x: 18, y: 10 })

  return (
    <div className={styles.bg}>
      <img
        ref={imgRef}
        className={styles.image}
        src={heroBg}
        alt="SLT-MOBITEL fleet vehicle on a highway"
        fetchPriority="high"
        decoding="async"
      />
      <div className={styles.shade} aria-hidden="true" />
    </div>
  )
}
