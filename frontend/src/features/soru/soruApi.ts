import { apiIstegi } from '../../shared/api/istemci'
import type { SoruEkleIstegi, SoruItem } from './tipler'

export function soruEkle(quizId: string, istek: SoruEkleIstegi): Promise<SoruItem> {
  return apiIstegi<SoruItem>(`/api/quizler/${quizId}/sorular`, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function sorulariListele(quizId: string): Promise<SoruItem[]> {
  return apiIstegi<SoruItem[]>(`/api/quizler/${quizId}/sorular`)
}
