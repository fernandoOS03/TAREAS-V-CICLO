package com.cibertec.service;

import java.util.List;
import java.util.Optional;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.stereotype.Service;

import com.cibertec.entity.ProveedorEntity;
import com.cibertec.repository.IProveedorRepository;

@Service
public class ProveedorService {
	 private final IProveedorRepository repository;
	 
	 @Autowired 
	 public ProveedorService(IProveedorRepository repository) {
	        this.repository = repository;
	 }
	 
	 public ProveedorEntity saveOrUpdate(ProveedorEntity entity) {
	        return repository.save(entity);
	    }

	 public Page<ProveedorEntity> findAll(Pageable pageable) {
	        return repository.findAll(pageable);
	    }

	 public Optional<ProveedorEntity> findById(Integer id) {
	        return repository.findById(id);
	    }

	  public void deleteById(Integer id) {
	        repository.deleteById(id);
	    }
}
