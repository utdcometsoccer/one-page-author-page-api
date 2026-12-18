export type Author = {
  isDefault: boolean
  id: string
  topLevelDomain: string
  secondLevelDomain: string
  languageName: string
  regionName: string
  authorName: string
  welcomeText: string
  aboutText: string
  headShotURL: string | null
  copyrightText: string
  emailAddress: string
}

export type Book = {
  id: string
  authorID: string
  title: string
  description: string
  url: string
  cover: string
  isFeaturedHeroBook: boolean
  subtitle: string | null
  coverImageAlt: string | null
  primaryCtaLabel: string | null
  primaryCtaUrl: string | null
  secondaryCtaLabel: string | null
  secondaryCtaUrl: string | null
  formats: string[]
}

export type AuthorAdminData = {
  author: Author
  books: Book[]
}

export type AuthorSummary = {
  id: string
  authorName: string
  emailAddress: string
  topLevelDomain: string
  secondLevelDomain: string
  languageName: string
  regionName: string
}
