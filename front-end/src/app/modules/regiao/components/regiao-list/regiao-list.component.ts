import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { Regiao, RegiaoCreateDto, RegiaoUpdateDto, Cidade } from 'src/app/models/regiao.model';
import { RegiaoService } from 'src/app/services/regiao.service';
import { ConfirmModalComponent } from '../confirm-modal/confirm-modal.component';
import { RegiaoModalComponent } from '../regiao-modal/regiao-modal.component';
import { CidadesModalComponent } from '../cidade-modal/cidades-modal.component';
import { ExportService } from 'src/app/services/export.service';

@Component({
  selector: 'app-regiao-list',
  templateUrl: './regiao-list.component.html',
  styleUrls: ['./regiao-list.component.scss']
})
export class RegiaoListComponent implements OnInit {
  regioes$: Observable<Regiao[]>;
  selectedRegioes: Set<string> = new Set();
  isLoading = true;
  error: string | null = null;
  success: string | null = null;

  constructor(
    private regiaoService: RegiaoService,
    private modalService: NgbModal,
    private exportService: ExportService
  ) {
    this.regioes$ = this.regiaoService.getRegioes();
  }

  ngOnInit() {
    this.regioes$.subscribe({
      next: (regioes) => {
        console.log('Regiões recebidas:', regioes);
        this.isLoading = false;
      },
      error: (err) => {
        this.error = 'Erro ao carregar regiões';
        this.isLoading = false;
        console.error('Erro:', err);
      }
    });
  }

  openModal(regiao?: Regiao): void {
    const modalRef = this.modalService.open(RegiaoModalComponent, { size: 'lg' });
    
    modalRef.componentInstance.regiao = regiao ? { 
      ...regiao 
    } : { 
      nome: '', 
      ativo: true, 
      cidades: [] 
    };
    
    modalRef.result.then((result) => {
      if (result) {
        this.salvarRegiao(result, regiao?.id);
      }
    }).catch(() => {});
  }

  openDeleteModal(regiao: Regiao): void {
    const modalRef = this.modalService.open(ConfirmModalComponent);
    modalRef.componentInstance.title = 'Confirmar Exclusão';
    modalRef.componentInstance.message = `Deseja realmente excluir a região "${regiao.nome}"?`;
    
    modalRef.result.then((confirm) => {
      if (confirm) {
        this.deleteRegiao(regiao.id);
      }
    }).catch(() => {});
  }

  toggleRegiaoSelection(id: string): void {
    if (this.selectedRegioes.has(id)) {
      this.selectedRegioes.delete(id);
    } else {
      this.selectedRegioes.add(id);
    }
  }

  toggleAllSelection(event: any): void {
    if (event.target.checked) {
      this.regioes$.subscribe(regioes => {
        regioes.forEach(regiao => this.selectedRegioes.add(regiao.id));
      });
    } else {
      this.selectedRegioes.clear();
    }
  }

  toggleSingleStatus(id: string, ativo: boolean): void {
    const modalRef = this.modalService.open(ConfirmModalComponent);
    const action = ativo ? 'ativar' : 'desativar';
    modalRef.componentInstance.title = `Confirmar ${action}`;
    modalRef.componentInstance.message = `Deseja ${action} esta região?`;
    
    modalRef.result.then((confirm) => {
      if (confirm) {
        this.regiaoService.bulkToggleStatus([id], ativo).subscribe({
          next: () => this.refreshList(),
          error: (err) => console.error('Erro:', err)
        });
      }
    }).catch(() => {});
  }

  private salvarRegiao(regiaoData: any, existingId?: string): void {
    this.error = null;
    this.success = null;

    if (existingId) {
      const updateDto: RegiaoUpdateDto = {
        id: existingId,
        nome: regiaoData.nome,
        ativo: regiaoData.ativo,
        cidades: regiaoData.cidades.map((c: any) => ({ 
          cidadeId: c.cidadeId || c.id
        }))
      };
      
      this.regiaoService.updateRegiao(updateDto).subscribe({
        next: () => {
          this.success = 'Região atualizada com sucesso!';
          this.refreshList();
          
          setTimeout(() => {
            this.success = null;
          }, 5000);
        },
        error: (err: any) => {
          this.error = err.error;
          console.error('Erro:', err.error);
          
          setTimeout(() => {
            this.error = null;
          }, 8000);
        }
      });
    } else {
      const createDto: RegiaoCreateDto = {
        nome: regiaoData.nome,
        cidades: regiaoData.cidades.map((c: any) => ({ 
          cidadeId: c.cidadeId || c.id
        }))
      };
      
      this.regiaoService.createRegiao(createDto).subscribe({
        next: () => {
          this.success = 'Região criada com sucesso!';
          this.refreshList();
          
          setTimeout(() => {
            this.success = null;
          }, 5000);
        },
        error: (err: any) => {
          this.error = err.error;
          console.error('Erro:', err.error);
          
          setTimeout(() => {
            this.error = null;
          }, 8000);
        }
      });
    }
  }

  private deleteRegiao(id: string): void {
    this.regiaoService.deleteRegiao(id).subscribe({
      next: () => this.refreshList(),
      error: (err) => console.error('Erro:', err)
    });
  }

  private refreshList(): void {
    this.regioes$ = this.regiaoService.getRegioes();
    this.selectedRegioes.clear();
    this.isLoading = true;
    this.regioes$.subscribe({
      next: () => this.isLoading = false,
      error: (err) => {
        this.error = 'Erro ao carregar regiões';
        this.isLoading = false;
        console.error('Erro:', err);
      }
    });
  }

  trackByRegiaoId(index: number, regiao: Regiao): string {
    return regiao.id;
  }

  openCidadesModal(regiao: Regiao): void {
    const modalRef = this.modalService.open(CidadesModalComponent, { size: 'lg' });
    
    const cidades = regiao.cidades?.map(rc => ({
      id: rc.cidadeId,
      nome: rc.cidadeNome || 'Nome não disponível',
      uf: rc.cidadeUF || 'UF não disponível'
    })) || [];
    
    modalRef.componentInstance.cidades = cidades;
    modalRef.componentInstance.regiaoNome = regiao.nome;
  }

   exportToExcel(): void {
    this.regioes$.subscribe(regioes => {

      const dataToExport = regioes.map(regiao => ({
        'Nome': regiao.nome,
        'Status': regiao.ativo ? 'Ativa' : 'Inativa',
        'Quantidade de Cidades': regiao.cidades?.length || 0,
        'Cidades': regiao.cidades?.map(c => c.cidadeNome).join(', ') || 'Nenhuma'
      }));

      this.exportService.exportToExcel(dataToExport, 'regioes');
      
      this.success = 'Exportação realizada com sucesso!';
      setTimeout(() => this.success = null, 3000);
    });
  }
}