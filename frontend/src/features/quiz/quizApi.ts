import { apiIstegi } from '../../shared/api/istemci'
import type { QuizDetay, QuizEkleIstegi, QuizItem } from './tipler'

const BASE_PATH = '/api/quizler'

export function quizleriListele(kullaniciId: string): Promise<QuizItem[]> {
  return apiIstegi<QuizItem[]>(`${BASE_PATH}?kullaniciId=${encodeURIComponent(kullaniciId)}`)
}

export function quizOlustur(istek: QuizEkleIstegi): Promise<QuizItem> {
  return apiIstegi<QuizItem>(BASE_PATH, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function quizDetayGetir(quizId: string): Promise<QuizDetay> {
  return apiIstegi<QuizDetay>(`${BASE_PATH}/${quizId}`)
}

export function quizGuncelle(quizId: string, istek: Omit<QuizEkleIstegi, 'kullaniciId'>): Promise<void> {
  return apiIstegi<void>(`${BASE_PATH}/${quizId}`, { method: 'PUT', body: JSON.stringify(istek) })
}

export function quizSil(quizId: string): Promise<void> {
  return apiIstegi<void>(`${BASE_PATH}/${quizId}`, { method: 'DELETE' })
}
