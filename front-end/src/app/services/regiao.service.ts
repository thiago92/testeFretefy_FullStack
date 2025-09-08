import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Regiao, RegiaoCreateDto, RegiaoUpdateDto } from '../models/regiao.model';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root'
})
export class RegiaoService {

  constructor(private api: ApiService) { }

  getRegioes(): Observable<Regiao[]> {
    return this.api.get<Regiao[]>('api/regiao');
  }

  getRegiaoById(id: string): Observable<Regiao> {
    return this.api.get<Regiao>(`api/regiao/${id}`);
  }

  createRegiao(regiaoDto: RegiaoCreateDto): Observable<Regiao> {
    return this.api.post<Regiao>('api/regiao', regiaoDto);
  }

  updateRegiao(regiaoDto: RegiaoUpdateDto): Observable<Regiao> {
    return this.api.put<Regiao>(`api/regiao/${regiaoDto.id}`, regiaoDto);
  }

  deleteRegiao(id: string): Observable<any> {
    return this.api.delete(`api/regiao/${id}`);
  }

  toggleStatus(id: string, ativo: boolean): Observable<any> {
    const action = ativo ? 'activate' : 'deactivate';
    return this.api.post(`api/regiao/${action}`, { ids: [id] });
  }

  bulkToggleStatus(ids: string[], ativo: boolean): Observable<any> {
    const action = ativo ? 'activate' : 'deactivate';
    return this.api.post(`api/regiao/${action}`, { ids });
  }
}