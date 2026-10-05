use std::future::Future;
use std::pin::Pin;

use n0_future::boxed::BoxStream;
use n0_watcher::{Disconnected, Watcher};

pub trait DynWatcher<T>: Send + Sync {
    fn get(&mut self) -> T;
    fn update(&mut self) -> bool;
    fn peek(&self) -> T;
    fn is_connected(&self) -> bool;
    fn updated(&mut self) -> Pin<Box<dyn Future<Output = Result<T, Disconnected>> + Send + '_>>;
    fn clone_box(&self) -> Box<dyn DynWatcher<T>>;
    fn stream(self: Box<Self>) -> BoxStream<T>;
    fn stream_updates_only(self: Box<Self>) -> BoxStream<T>;
}

impl<W> DynWatcher<W::Value> for W
where
    W: Watcher + Send + Sync + Unpin + 'static,
    W::Value: Send + Sync + Unpin + 'static,
{
    fn get(&mut self) -> W::Value {
        Watcher::get(self)
    }

    fn update(&mut self) -> bool {
        Watcher::update(self)
    }

    fn peek(&self) -> W::Value {
        Watcher::peek(self).clone()
    }

    fn is_connected(&self) -> bool {
        Watcher::is_connected(self)
    }

    fn updated(&mut self) -> Pin<Box<dyn Future<Output = Result<W::Value, Disconnected>> + Send + '_>> {
        Box::pin(Watcher::updated(self))
    }

    fn clone_box(&self) -> Box<dyn DynWatcher<W::Value>> {
        Box::new(self.clone())
    }

    fn stream(self: Box<Self>) -> BoxStream<W::Value> {
        Box::pin(Watcher::stream(*self))
    }

    fn stream_updates_only(self: Box<Self>) -> BoxStream<W::Value> {
        Box::pin(Watcher::stream_updates_only(*self))
    }
}

pub async fn initialized<T: Clone>(w: &mut dyn DynWatcher<Option<T>>) -> T {
    loop {
        if let Some(v) = w.get() {
            return v;
        }
        if w.updated().await.is_err() {
            std::future::pending::<()>().await;
        }
    }
}
