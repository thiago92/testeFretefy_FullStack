import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { Cidade } from '../models/regiao.model';

@Injectable({
  providedIn: 'root'
})
export class CidadeService {

  constructor(private api: ApiService) { }

  getCidades(): Observable<Cidade[]> {
    return this.api.get<Cidade[]>('api/cidade');
  }

  getCidadeById(id: string): Observable<Cidade> {
    return this.api.get<Cidade>(`api/cidade/${id}`);
  }

  getCidadesByUf(uf: string): Observable<Cidade[]> {
    return this.api.get<Cidade[]>(`api/cidade?uf=${uf}`);
  }

  searchCidades(term: string): Observable<Cidade[]> {
    return this.api.get<Cidade[]>(`api/cidade?terms=${term}`);
  }

  // Cache local para melhor performance
  private cidadesCache: Cidade[] = [];
  
  getCidadesCache(): Observable<Cidade[]> {
    if (this.cidadesCache.length > 0) {
      return new Observable(observer => {
        observer.next(this.cidadesCache);
        observer.complete();
      });
    }
    
    return new Observable(observer => {
      this.getCidades().subscribe({
        next: (cidades) => {
          this.cidadesCache = cidades;
          observer.next(cidades);
          observer.complete();
        },
        error: (err) => observer.error(err)
      });
    });
  }
}