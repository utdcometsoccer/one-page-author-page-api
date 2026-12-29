import { lazy, Suspense, useCallback, useEffect, useMemo, useState, type FormEvent, type ReactNode } from 'react'
import {
  BookOpen,
  Check,
  ChevronLeft,
  ChevronRight,
  CircleAlert,
  Cloud,
  FileText,
  Globe2,
  Image,
  LoaderCircle,
  LogOut,
  Plus,
  Search,
  ShieldCheck,
  Trash2,
  UserRound,
} from 'lucide-react'
import { apiRequest } from './api'
import { authEnabled } from './appConfig'
import type { Author, AuthorAdminData, AuthorSummary, Book } from './types'
import './App.css'

const pageSize = 10
const EntraAdmin = lazy(() => import('./EntraAdmin'))

function App() {
  if (!authEnabled) {
    return <AdminPage getAccessToken={async () => undefined} onSignOut={undefined} />
  }

  return <Suspense fallback={<div className="loading-state"><LoaderCircle className="spin" size={22} /> Loading sign-in…</div>}>
    <EntraAdmin />
  </Suspense>
}

type AdminPageProps = {
  getAccessToken: () => Promise<string | undefined>
  onSignOut: (() => void) | undefined
  authenticationError?: string
}

export function AdminPage({ getAccessToken, onSignOut, authenticationError }: AdminPageProps) {
  const [authors, setAuthors] = useState<AuthorSummary[]>([])
  const [page, setPage] = useState(1)
  const [activeId, setActiveId] = useState('')
  const [editor, setEditor] = useState<AuthorAdminData | null>(null)
  const [activeTab, setActiveTab] = useState<'profile' | 'books'>('profile')
  const [search, setSearch] = useState('')
  const [loadingAuthors, setLoadingAuthors] = useState(true)
  const [loadingEditor, setLoadingEditor] = useState(false)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [saved, setSaved] = useState(false)

  const loadAuthors = useCallback(async () => {
    setLoadingAuthors(true)
    setError('')
    try {
      const token = await getAccessToken()
      const result = await apiRequest<AuthorSummary[]>(`/management/authors?page=${page}`, token)
      setAuthors(result)
      setActiveId((current) => result.some((author) => author.id === current) ? current : '')
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    } finally {
      setLoadingAuthors(false)
    }
  }, [getAccessToken, page])

  useEffect(() => {
    void loadAuthors()
  }, [loadAuthors])

  useEffect(() => {
    if (!activeId) {
      setEditor(null)
      return
    }

    let cancelled = false
    const loadEditor = async () => {
      setLoadingEditor(true)
      setError('')
      try {
        const token = await getAccessToken()
        const result = await apiRequest<AuthorAdminData>(`/management/authors/${activeId}`, token)
        if (!cancelled) setEditor(result)
      } catch (requestError) {
        if (!cancelled) setError(getErrorMessage(requestError))
      } finally {
        if (!cancelled) setLoadingEditor(false)
      }
    }

    void loadEditor()
    return () => { cancelled = true }
  }, [activeId, getAccessToken])

  const filteredAuthors = useMemo(() => {
    const term = search.trim().toLocaleLowerCase()
    if (!term) return authors
    return authors.filter((author) =>
      [author.authorName, author.emailAddress, author.secondLevelDomain]
        .some((value) => value?.toLocaleLowerCase().includes(term)),
    )
  }, [authors, search])

  const updateAuthor = <K extends keyof Author>(key: K, value: Author[K]) => {
    setSaved(false)
    setEditor((current) => current
      ? { ...current, author: { ...current.author, [key]: value } }
      : current)
  }

  const updateBook = <K extends keyof Book>(bookIndex: number, key: K, value: Book[K]) => {
    setSaved(false)
    setEditor((current) => {
      if (!current) return current
      const books = current.books.map((book, index) =>
        index === bookIndex ? { ...book, [key]: value } : book,
      )
      if (key === 'isFeaturedHeroBook' && value === true) {
        for (let index = 0; index < books.length; index++) {
          if (index !== bookIndex)
            books[index] = { ...books[index], isFeaturedHeroBook: false }
        }
      }
      return { ...current, books }
    })
  }

  const addBook = () => {
    setSaved(false)
    setActiveTab('books')
    setEditor((current) => current
      ? {
          ...current,
          books: [...current.books, {
            id: '',
            authorID: current.author.id,
            title: '',
            description: '',
            url: '',
            cover: '',
            isFeaturedHeroBook: false,
            subtitle: '',
            coverImageAlt: '',
            primaryCtaLabel: '',
            primaryCtaUrl: '',
            secondaryCtaLabel: '',
            secondaryCtaUrl: '',
            formats: [],
          }],
        }
      : current)
  }

  const removeBook = (bookIndex: number) => {
    setSaved(false)
    setEditor((current) => current
      ? { ...current, books: current.books.filter((_, index) => index !== bookIndex) }
      : current)
  }

  const save = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    if (!editor) return

    setSaving(true)
    setError('')
    setSaved(false)
    try {
      const token = await getAccessToken()
      const result = await apiRequest<AuthorAdminData>(
        `/management/authors/${editor.author.id}`,
        token,
        { method: 'PUT', body: JSON.stringify(editor) },
      )
      setEditor(result)
      setSaved(true)
      await loadAuthors()
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <a className="brand" href="/" aria-label="Author Studio home">
          <span className="brand-mark"><BookOpen size={20} /></span>
          <span>author<span className="brand-light">studio</span></span>
        </a>
        <div className="topbar-right">
          {authEnabled
            ? <span className="auth-status"><ShieldCheck size={14} /> Entra ID connected</span>
            : <span className="auth-status auth-status-local"><Cloud size={14} /> Local development · auth off</span>}
          {onSignOut && (
            <button className="icon-button signout-button" onClick={onSignOut} title="Sign out" aria-label="Sign out">
              <LogOut size={17} />
            </button>
          )}
        </div>
      </header>

      <main className="workspace">
        <aside className="author-sidebar">
          <div className="sidebar-heading">
            <div>
              <p className="eyebrow">WORKSPACE</p>
              <h2>Authors <span className="count-badge">{authors.length}</span></h2>
            </div>
          </div>
          <label className="search-field">
            <Search size={16} />
            <input
              aria-label="Search authors"
              placeholder="Search authors"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />
            <kbd>/</kbd>
          </label>

          <div className="author-list" aria-live="polite">
            {loadingAuthors && <div className="sidebar-message"><LoaderCircle className="spin" size={18} /> Loading authors…</div>}
            {!loadingAuthors && filteredAuthors.map((author) => (
              <button
                className={`author-list-item ${activeId === author.id ? 'selected' : ''}`}
                key={author.id}
                onClick={() => { setActiveId(author.id); setActiveTab('profile'); setSaved(false) }}
              >
                <span className="avatar">{initials(author.authorName)}</span>
                <span className="author-list-copy">
                  <strong>{author.authorName || 'Unnamed author'}</strong>
                  <small>{author.secondLevelDomain}.{author.topLevelDomain}</small>
                </span>
                {author.id === activeId && <span className="active-dot" />}
              </button>
            ))}
            {!loadingAuthors && filteredAuthors.length === 0 && (
              <div className="sidebar-message">{search ? 'No matching authors.' : 'No authors on this page.'}</div>
            )}
          </div>

          <div className="pagination">
            <span>Page {page}</span>
            <div>
              <button
                className="icon-button"
                aria-label="Previous page"
                disabled={page === 1 || loadingAuthors}
                onClick={() => { setPage((current) => Math.max(1, current - 1)); setActiveId('') }}
              ><ChevronLeft size={17} /></button>
              <button
                className="icon-button"
                aria-label="Next page"
                disabled={authors.length < pageSize || loadingAuthors}
                onClick={() => { setPage((current) => current + 1); setActiveId('') }}
              ><ChevronRight size={17} /></button>
            </div>
          </div>
        </aside>

        <section className="editor-area">
          {authenticationError && <div className="notice notice-error" role="alert"><CircleAlert size={17} /> {authenticationError}</div>}
          {!activeId && !loadingAuthors && (
            <div className="empty-state">
              <div className="empty-icon"><UserRound size={25} /></div>
              <h1>Select an author</h1>
              <p>Choose an author from the list to view and edit their profile.</p>
            </div>
          )}
          {loadingEditor && (
            <div className="loading-state"><LoaderCircle className="spin" size={22} /> Loading author profile…</div>
          )}
          {editor && !loadingEditor && (
            <form className="editor-form" onSubmit={(event) => void save(event)}>
              <div className="editor-header">
                <div>
                  <div className="breadcrumb"><span>Authors</span><span className="breadcrumb-divider">/</span><strong>{editor.author.authorName}</strong></div>
                  <h1>{editor.author.authorName || 'Untitled author'}</h1>
                  <p className="editor-subtitle">Update this author's public profile and book catalog.</p>
                </div>
                <div className="editor-header-actions">
                  {saved && <span className="saved-state"><Check size={15} /> Saved</span>}
                  <button className="button button-primary save-top" disabled={saving}>
                    {saving ? <LoaderCircle className="spin" size={16} /> : <Check size={16} />}
                    {saving ? 'Saving…' : 'Save changes'}
                  </button>
                </div>
              </div>

              {error && <div className="notice notice-error" role="alert"><CircleAlert size={17} /> {error}</div>}

              <div className="tabbar" role="tablist" aria-label="Author sections">
                <button type="button" className={`tab ${activeTab === 'profile' ? 'active' : ''}`} onClick={() => setActiveTab('profile')}>
                  <UserRound size={16} /> Profile
                </button>
                <button type="button" className={`tab ${activeTab === 'books' ? 'active' : ''}`} onClick={() => setActiveTab('books')}>
                  <BookOpen size={16} /> Books <span className="tab-count">{editor.books.length}</span>
                </button>
              </div>

              {activeTab === 'profile'
                ? <ProfileFields author={editor.author} onChange={updateAuthor} />
                : <BooksEditor books={editor.books} onAdd={addBook} onChange={updateBook} onRemove={removeBook} />}

              <div className="form-footer">
                <span className="footer-hint"><ShieldCheck size={15} /> Changes are saved to the author database.</span>
                <button className="button button-primary" disabled={saving}>
                  {saving ? <LoaderCircle className="spin" size={16} /> : <Check size={16} />}
                  {saving ? 'Saving…' : 'Save changes'}
                </button>
              </div>
            </form>
          )}
        </section>
      </main>
    </div>
  )
}

type ProfileFieldsProps = {
  author: Author
  onChange: <K extends keyof Author>(key: K, value: Author[K]) => void
}

function ProfileFields({ author, onChange }: ProfileFieldsProps) {
  return (
    <div className="form-content">
      <section className="form-section">
        <div className="section-title">
          <div className="section-icon"><UserRound size={17} /></div>
          <div><h2>Author profile</h2><p>Identity and public-facing details.</p></div>
        </div>
        <div className="field-grid">
          <Field label="Author name" required>
            <input required value={author.authorName} onChange={(event) => onChange('authorName', event.target.value)} />
          </Field>
          <Field label="Email address" required>
            <input type="email" required value={author.emailAddress} onChange={(event) => onChange('emailAddress', event.target.value)} />
          </Field>
          <Field label="Welcome text" wide>
            <textarea rows={3} value={author.welcomeText} onChange={(event) => onChange('welcomeText', event.target.value)} />
          </Field>
          <Field label="Author bio" wide>
            <textarea rows={6} value={author.aboutText} onChange={(event) => onChange('aboutText', event.target.value)} />
          </Field>
          <Field label="Headshot image URL" wide>
            <div className="input-with-icon"><Image size={16} /><input type="text" inputMode="url" value={author.headShotURL ?? ''} onChange={(event) => onChange('headShotURL', event.target.value)} placeholder="https://… or /images/headshot.jpg" /></div>
          </Field>
          <Field label="Copyright text" wide>
            <input value={author.copyrightText} onChange={(event) => onChange('copyrightText', event.target.value)} />
          </Field>
        </div>
      </section>

      <section className="form-section">
        <div className="section-title">
          <div className="section-icon"><Globe2 size={17} /></div>
          <div><h2>Domain & locale</h2><p>Controls where this author profile appears.</p></div>
        </div>
        <div className="field-grid field-grid-3">
          <Field label="Top-level domain" required>
            <input required value={author.topLevelDomain} onChange={(event) => onChange('topLevelDomain', event.target.value)} />
          </Field>
          <Field label="Second-level domain" required>
            <input required value={author.secondLevelDomain} onChange={(event) => onChange('secondLevelDomain', event.target.value)} />
          </Field>
          <Field label="Language" required>
            <input required value={author.languageName} onChange={(event) => onChange('languageName', event.target.value)} />
          </Field>
          <Field label="Region" required>
            <input required value={author.regionName} onChange={(event) => onChange('regionName', event.target.value)} />
          </Field>
        </div>
        <label className="toggle-row">
          <span><strong>Default author for this domain</strong><small>Use this profile as the domain's default author.</small></span>
          <input type="checkbox" checked={author.isDefault} onChange={(event) => onChange('isDefault', event.target.checked)} />
        </label>
      </section>

      <section className="form-section metadata-section">
        <div className="section-title">
          <div className="section-icon"><FileText size={17} /></div>
          <div><h2>Record details</h2><p>System identifiers are read-only.</p></div>
        </div>
        <div className="metadata-grid">
          <div><span>Author ID</span><code>{author.id}</code></div>
        </div>
      </section>
    </div>
  )
}

type BooksEditorProps = {
  books: Book[]
  onAdd: () => void
  onChange: <K extends keyof Book>(bookIndex: number, key: K, value: Book[K]) => void
  onRemove: (bookIndex: number) => void
}

function BooksEditor({ books, onAdd, onChange, onRemove }: BooksEditorProps) {
  return (
    <div className="form-content books-content">
      <div className="books-heading">
        <div>
          <h2>Book catalog</h2>
          <p>Manage titles, artwork, links, formats, and the featured homepage book.</p>
        </div>
        <button type="button" className="button button-secondary" onClick={onAdd}><Plus size={16} /> Add book</button>
      </div>
      {books.length === 0 && (
        <div className="no-books">
          <div className="empty-icon"><BookOpen size={23} /></div>
          <h3>No books yet</h3>
          <p>Add a book to build this author's catalog.</p>
          <button type="button" className="button button-primary" onClick={onAdd}><Plus size={16} /> Add first book</button>
        </div>
      )}
      {books.map((book, index) => (
        <section className="book-card" key={book.id || `new-${index}`}>
          <div className="book-card-header">
            <div className="book-card-title">
              <span className="book-number">{String(index + 1).padStart(2, '0')}</span>
              <div><strong>{book.title || 'New book'}</strong><small>{book.id ? `ID ${book.id}` : 'Unsaved book'}</small></div>
            </div>
            <button type="button" className="icon-button danger-icon" aria-label={`Remove ${book.title || 'book'}`} title="Remove book" onClick={() => onRemove(index)}>
              <Trash2 size={17} />
            </button>
          </div>
          <div className="field-grid">
            <Field label="Title" required>
              <input required value={book.title} onChange={(event) => onChange(index, 'title', event.target.value)} />
            </Field>
            <Field label="Subtitle">
              <input value={book.subtitle ?? ''} onChange={(event) => onChange(index, 'subtitle', event.target.value)} />
            </Field>
            <Field label="Description" wide>
              <textarea rows={4} value={book.description} onChange={(event) => onChange(index, 'description', event.target.value)} />
            </Field>
            <Field label="Book URL" required>
              <input type="url" required value={book.url} onChange={(event) => onChange(index, 'url', event.target.value)} placeholder="https://…" />
            </Field>
            <Field label="Cover image URL" required>
              <input type="text" inputMode="url" required value={book.cover} onChange={(event) => onChange(index, 'cover', event.target.value)} placeholder="https://… or /images/cover.jpg" />
            </Field>
            <Field label="Cover image alt text">
              <input value={book.coverImageAlt ?? ''} onChange={(event) => onChange(index, 'coverImageAlt', event.target.value)} />
            </Field>
            <Field label="Formats" hint="Separate formats with commas.">
              <input value={book.formats.join(', ')} onChange={(event) => onChange(index, 'formats', splitFormats(event.target.value))} placeholder="Hardcover, eBook, Audiobook" />
            </Field>
          </div>
          <div className="cta-fields">
            <p className="subsection-label">Primary call to action</p>
            <div className="field-grid">
              <Field label="Button label">
                <input value={book.primaryCtaLabel ?? ''} onChange={(event) => onChange(index, 'primaryCtaLabel', event.target.value)} />
              </Field>
              <Field label="Button URL">
                <input type="url" value={book.primaryCtaUrl ?? ''} onChange={(event) => onChange(index, 'primaryCtaUrl', event.target.value)} placeholder="https://…" />
              </Field>
            </div>
            <p className="subsection-label">Secondary call to action</p>
            <div className="field-grid">
              <Field label="Button label">
                <input value={book.secondaryCtaLabel ?? ''} onChange={(event) => onChange(index, 'secondaryCtaLabel', event.target.value)} />
              </Field>
              <Field label="Button URL">
                <input type="url" value={book.secondaryCtaUrl ?? ''} onChange={(event) => onChange(index, 'secondaryCtaUrl', event.target.value)} placeholder="https://…" />
              </Field>
            </div>
          </div>
          <label className={`featured-row ${book.isFeaturedHeroBook ? 'featured-selected' : ''}`}>
            <span className="featured-star">✦</span>
            <span><strong>Featured hero book</strong><small>Highlight this book in the homepage hero.</small></span>
            <input
              type="checkbox"
              checked={book.isFeaturedHeroBook}
              onChange={(event) => onChange(index, 'isFeaturedHeroBook', event.target.checked)}
            />
          </label>
        </section>
      ))}
      {books.length > 0 && <button type="button" className="add-book-link" onClick={onAdd}><Plus size={16} /> Add another book</button>}
    </div>
  )
}

type FieldProps = {
  label: string
  required?: boolean
  wide?: boolean
  hint?: string
  children: ReactNode
}

function Field({ label, required, wide, hint, children }: FieldProps) {
  return (
    <label className={`field ${wide ? 'field-wide' : ''}`}>
      <span className="field-label">{label}{required && <span className="required-mark"> *</span>}</span>
      {children}
      {hint && <small className="field-hint">{hint}</small>}
    </label>
  )
}

function getErrorMessage(error: unknown) {
  return error instanceof Error ? error.message : 'Something went wrong. Please try again.'
}

function initials(name: string) {
  return name.trim().split(/\s+/).slice(0, 2).map((part) => part[0]?.toUpperCase()).join('') || 'AU'
}

function splitFormats(value: string) {
  return value.split(',').map((format) => format.trim()).filter(Boolean)
}

export default App
