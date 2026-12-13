import { apiIstegi } from '../../shared/api/istemci'
import type { SoruDeposuItem, SoruEkleIstegi, SoruItem } from './tipler'

export function soruEkle(quizId: string, istek: SoruEkleIstegi): Promise<SoruItem> {
  return apiIstegi<SoruItem>(`/api/quizler/${quizId}/sorular`, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function sorulariListele(quizId: string): Promise<SoruItem[]> {
  return apiIstegi<SoruItem[]>(`/api/quizler/${quizId}/sorular`)
}

export function soruGuncelle(quizId: string, soruId: string, istek: SoruEkleIstegi): Promise<SoruItem> {
  return apiIstegi<SoruItem>(`/api/quizler/${quizId}/sorular/${soruId}`, {
    method: 'PUT',
    body: JSON.stringify(istek),
  })
}

export function soruSil(quizId: string, soruId: string): Promise<void> {
  return apiIstegi<void>(`/api/quizler/${quizId}/sorular/${soruId}`, { method: 'DELETE' })
}

export function soruKopyala(hedefQuizId: string, kaynakSoruId: string): Promise<SoruItem> {
  return apiIstegi<SoruItem>(`/api/quizler/${hedefQuizId}/sorular/kopyala`, {
    method: 'POST',
    body: JSON.stringify({ kaynakSoruId }),
  })
}

export function soruDeposu(kullaniciId: string, ara = ''): Promise<SoruDeposuItem[]> {
  const q = new URLSearchParams({ kullaniciId, ara })
  return apiIstegi<SoruDeposuItem[]>(`/api/sorular?${q}`)
}

export interface TopluSonuc {
  etkilenen: number
  mesaj: string
}

const toplu = (islem: string, govde: object) =>
  apiIstegi<TopluSonuc>(`/api/sorular/toplu/${islem}`, { method: 'POST', body: JSON.stringify(govde) })

/** klasorId null: secili sorulari klasorden cikarir */
export const topluTasi = (kullaniciId: string, soruIdleri: string[], klasorId: string | null) =>
  toplu('tasi', { kullaniciId, soruIdleri, klasorId })

export const topluKopyala = (kullaniciId: string, soruIdleri: string[], hedefQuizId: string) =>
  toplu('kopyala', { kullaniciId, soruIdleri, hedefQuizId })

export const topluSil = (kullaniciId: string, soruIdleri: string[]) => toplu('sil', { kullaniciId, soruIdleri })
