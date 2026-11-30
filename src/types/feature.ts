/** Names of the line icons used on the feature cards. */
export type FeatureIconName =
  | 'vehicle'
  | 'location'
  | 'shield'
  | 'calendar'
  | 'fuel'
  | 'report'

/** One glass card in the home page feature strip. */
export interface Feature {
  id: string
  title: string
  icon: FeatureIconName
}
