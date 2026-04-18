import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { TemplateService } from '../../services/template.service';
import { DocumentService } from '../../services/document.service';
import { AuthService } from '../../services/auth.service';
import { TemplateDto, TemplateField } from '../../models/models';

@Component({
  selector: 'app-template-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './template-detail.component.html',
  styleUrls: ['./template-detail.component.scss'],
})
export class TemplateDetailComponent implements OnInit {
  template: TemplateDto | null = null;
  fields: TemplateField[] = [];
  fieldValues: Record<string, string> = {};
  docName = '';
  loading = true;
  saving = false;
  error = '';
  previewHtml = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private templateService: TemplateService,
    private documentService: DocumentService,
    private auth: AuthService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.templateService.getById(id).subscribe({
      next: (t) => {
        this.template = t;
        this.fields = this.parseFields(t.fieldsJson);
        this.fields.forEach(f => (this.fieldValues[f.name] = ''));
        this.updatePreview();
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load template.'; this.loading = false; },
    });
  }

  parseFields(json?: string | null): TemplateField[] {
    if (!json) return [];
    try { return JSON.parse(json); } catch { return []; }
  }

  updatePreview(): void {
    if (!this.template?.content) return;
    let content = this.template.content;
    this.fields.forEach(f => {
      const val = this.fieldValues[f.name] || `<u>${f.label}</u>`;
      content = content.replace(new RegExp(`{{\\s*${f.name}\\s*}}`, 'g'), `<u>${val}</u>`);
    });
    this.previewHtml = content;
  }

  save(): void {
    if (!this.template) return;
    const user = this.auth.currentUser$.value;
    if (!user) return;
    this.saving = true;
    this.documentService.create({
      userId: user.id,
      templateId: this.template.id,
      dataJson: JSON.stringify(this.fieldValues),
      name: this.docName || this.template.title || 'Document',
    }).subscribe({
      next: (doc) => this.router.navigate(['/my-templates', doc.id]),
      error: () => { this.error = 'Failed to save document.'; this.saving = false; },
    });
  }

  goBack(): void { this.router.navigate(['/templates']); }
}
