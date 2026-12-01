import type { CSSProperties } from 'react'
import type { Feature } from '../../../types/feature'
import { FeatureIcon } from './featureIcons'
import styles from './FeatureCard.module.css'

interface FeatureCardProps {
  feature: Feature
  /** Position in the strip; staggers the fly-in and shine delays. */
  index: number
}

/** One glass card: flies in from the right in 3D, then a shine sweeps across. */
export default function FeatureCard({ feature, index }: FeatureCardProps) {
  return (
    <li className={styles.card} style={{ '--i': index } as CSSProperties} title={feature.title}>
      <FeatureIcon name={feature.icon} className={styles.icon} />
      <span className={styles.label}>{feature.title}</span>
    </li>
  )
}
