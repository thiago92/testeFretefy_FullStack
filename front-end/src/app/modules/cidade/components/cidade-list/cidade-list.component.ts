import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { Cidade } from 'src/app/models/regiao.model';
import { CidadeService } from 'src/app/services/cidade.service';

@Component({
  selector: 'app-cidade-list',
  templateUrl: './cidade-list.component.html',
  styleUrls: ['./cidade-list.component.scss']
})
export class CidadeListComponent implements OnInit {

  cidades$: Observable<Cidade[]>;
  isLoading = true;
  error: string | null = null;

  constructor(private cidadeService: CidadeService) {
    this.cidades$ = this.cidadeService.getCidades();
  }

  ngOnInit() {
    this.cidades$.subscribe({
      next: () => {
        this.isLoading = false;
      },
      error: (err) => {
        this.error = 'Erro ao carregar cidades';
        this.isLoading = false;
        console.error('Erro:', err);
      }
    });
  }

  trackByCidadeId(index: number, cidade: Cidade): string {
    return cidade.id;
  }

}
