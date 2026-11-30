import type { CSSProperties } from 'react'
import styles from './HeroCopy.module.css'

const HEADLINE_LINES = ['Smarter', 'Vehicle', 'Management.'] as const

/** Headline (lines slide in one by one, last line green), tagline and description. */
export default function HeroCopy() {
  return (
    <>
      <h1 className={styles.headline}>
        {HEADLINE_LINES.map((line, i) => (
          <span key={line} className={styles.line} style={{ '--i': i } as CSSProperties}>
            {line}
          </span>
        ))}
      </h1>

      <p className={styles.tagline}>
        <span className={styles.bar} aria-hidden="true" />
        Every journey. Every approval. One platform.
      </p>

      <p className={styles.desc}>
        The E-Running Chart Management System records vehicle trips, tracks fuel consumption
        and takes running charts through daily and monthly approval, all in one centralized
        platform.
      </p>
    </>
  )
}
